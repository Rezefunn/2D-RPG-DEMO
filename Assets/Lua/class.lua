local function class()
    local cls = {}

    cls._className = calssName
    cls.super = super
    cls._index = cls

    if super then
        setmetatable(cls, {_index = super})
    end

    function cls.new(...)
        local instance = setmetatable({}, cls)
        instance.class = cls
        if instance.ctor then
            instance:ctor(...)
        end
        
        return instance
    end

    return cls
end

return class