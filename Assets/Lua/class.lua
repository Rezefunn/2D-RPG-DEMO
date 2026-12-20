local function class()
    local cls = {}

    cls._className = className      -- 定义类名
    cls.super = super               -- 引用父类
    cls.__index = cls               -- 用于实现继承，查找方法时会先在自身查找，如果没有找到则会去父类查找

    if super then
        setmetatable(cls, {__index = super})    -- 设置元表，使得子类可以继承父类的方法
    end

    function cls.new(...)
        local instance = setmetatable({}, cls)
        instance.class = cls
        if instance.ctor then
            instance:ctor(...)  -- 等价于 instance.ctor(self, ...)
        end
        
        return instance
    end

    return cls
end

return class