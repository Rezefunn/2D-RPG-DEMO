local class = require("class")
local BaseView = class("BaseView")

function BaseView:ctor(gameObject)
    self.gameObject = gameObject
    self.transform = gameObject.transform
end

function BaseView:Awake() end
function BaseView:Start() end
function BaseView:Update() end
function BaseView:OnDestroy() end

function BaseView:Show()
    self.gameObject:SetActive(true)
end

function BaseView:Hide()
    self.gameObject:SetActive(false)
end

return BaseView