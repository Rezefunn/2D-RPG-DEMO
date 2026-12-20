local class = require("class")
local XLuaTest = class("XLuaTest")

function XLuaTest:ctor(gameObject)
    self.gameObject = gameObject
    self.transform = gameObject.transform
end