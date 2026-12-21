-- ObjectPool.lua
-- 通用 GameObject 对象池（纯 Lua 类，不依赖 MonoBehaviour）
-- 用法：
--   local pool = ObjectPool.new(prefab, 20, parentTransform)
--   local go = pool:Get()
--   pool:Return(go)
--   pool:Clear()

local class = require("class")
local ObjectPool = class("ObjectPool")

-- prefab: GameObject（或组件，会被 Instantiate 成 GameObject）
-- poolSize: 预热水池大小
-- parent: 可选，父节点 Transform，用于管理实例层级
function ObjectPool:ctor(prefab, poolSize, parent)
    self.prefab = prefab
    self.poolSize = poolSize or 20
    self.parent = parent

    -- 用数组 + head 下标实现 O(1) 出队，避免 table.remove 的搬移开销
    self.items = {}
    self.head = 1
    self.count = 0

    self:Init()
end

function ObjectPool:Init()
    for i = 1, self.poolSize do
        local go = self:Create()
        go:SetActive(false)
        self:Enqueue(go)
    end
end

-- 新建一个实例
function ObjectPool:Create()
    local go = CS.UnityEngine.Object.Instantiate(self.prefab)
    if self.parent ~= nil then
        go.transform:SetParent(self.parent, false)
    end
    return go
end

function ObjectPool:Enqueue(go)
    self.items[self.head + self.count] = go
    self.count = self.count + 1
end

function ObjectPool:Dequeue()
    local go = self.items[self.head]
    self.items[self.head] = nil
    self.head = self.head + 1
    self.count = self.count - 1

    -- 队列清空后归零下标，防止 items 无限增长
    if self.count == 0 then
        self.head = 1
    end

    return go
end

-- 取出对象；池空时新建一个
function ObjectPool:Get()
    local go
    if self.count == 0 then
        go = self:Create()
    else
        go = self:Dequeue()
    end
    go:SetActive(true)
    return go
end

-- 回收对象
function ObjectPool:Return(go)
    if go == nil then
        return
    end
    go:SetActive(false)
    self:Enqueue(go)
end

-- 销毁池内所有对象并清空池
function ObjectPool:Clear()
    for i = self.head, self.head + self.count - 1 do
        local go = self.items[i]
        if go ~= nil then
            CS.UnityEngine.Object.Destroy(go)
        end
        self.items[i] = nil
    end
    self.items = {}
    self.head = 1
    self.count = 0
end

return ObjectPool
