-- ArrowPool.lua
-- 箭矢对象池（LuaBehaviour 版，挂在场景对象上）
-- 对应原 C# 的 ArrowPool : ObjectPool<Arrow_RedHood>
--
-- 使用方式：
--   1. 场景中保留/新建一个 GameObject，把 LuaBehaviour 的 luaClassName 设为 "Pool.ArrowPool"
--   2. 其他 Lua 通过 require("Pool.ArrowPool").instance 访问单例
--      local arrowPool = ArrowPool.instance
--      local go = arrowPool:GetArrow()
--      arrowPool:ReturnArrow(go)

local class = require("class")
local BaseView = require("BaseView")
local ObjectPool = require("Pool.ObjectPool")

local ArrowPool = class("ArrowPool", BaseView)

-- 单例（对应 C# 的 public static ArrowPool instance）
ArrowPool.instance = nil

function ArrowPool:ctor(gameObject)
    BaseView.ctor(self, gameObject)

    self.poolSize = 20
    -- 箭矢预制体路径（Resources 下）；如果改用 Addressables，重写 Awake 或调用 Init 传入 prefab
    self.prefabPath = "Prefabs/Arrow"
    self.pool = nil
end

function ArrowPool:Awake()
    -- 单例校验：重复的池对象直接销毁
    if ArrowPool.instance ~= nil and ArrowPool.instance ~= self then
        CS.UnityEngine.Object.Destroy(self.gameObject)
        return
    end
    ArrowPool.instance = self

    local prefab = CS.UnityEngine.Resources.Load(self.prefabPath)
    if prefab == nil then
        error("[ArrowPool] 找不到箭矢预制体: " .. tostring(self.prefabPath))
    end

    self:Init(prefab, self.poolSize)
end

-- 允许外部（或 Addressables 加载完成后）用指定 prefab 初始化
function ArrowPool:Init(prefab, poolSize)
    if self.pool ~= nil then
        self.pool:Clear()
    end
    self.pool = ObjectPool.new(prefab, poolSize or self.poolSize, self.transform)
end

function ArrowPool:GetArrow()
    if self.pool == nil then
        return nil
    end
    return self.pool:Get()
end

-- 回收箭矢：先复位物理状态，再放回池
function ArrowPool:ReturnArrow(go)
    if self.pool == nil or go == nil then
        return
    end

    local rb = go:GetComponent(typeof(CS.UnityEngine.Rigidbody2D))
    if rb ~= nil then
        rb.velocity = CS.UnityEngine.Vector2.zero
    end

    self.pool:Return(go)
end

function ArrowPool:OnDestroy()
    if self.pool ~= nil then
        self.pool:Clear()
        self.pool = nil
    end
    if ArrowPool.instance == self then
        ArrowPool.instance = nil
    end
end

return ArrowPool
