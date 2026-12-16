// LuaBehaviour.cs
using UnityEngine;
using XLua;

[LuaCallCSharp]
public class LuaBehaviour : MonoBehaviour
{
    public string luaClassName; // 对应 Lua 侧的类名，例如 "PlayerController"

    private LuaTable luaInstance;       // Lua 侧的实例表（面向对象中的 this）
    private LuaFunction awakeFunc;
    private LuaFunction startFunc;
    private LuaFunction updateFunc;
    private LuaFunction onDestroyFunc;

    private LuaEnv LuaEnv => LuaManager.Instance.LuaEnv;

    void Awake()
    {
        if (string.IsNullOrEmpty(luaClassName)) return;

        // 1. 从 Lua 全局表获取“类”
        LuaTable classTable = LuaEnv.Global.Get<LuaTable>(luaClassName);
        if (classTable == null)
        {
            Debug.LogError($"Lua 类不存在: {luaClassName}");
            return;
        }

        // 2. 调用类的 new 方法创建实例
        LuaFunction newFunc = classTable.Get<LuaFunction>("new");
        if (newFunc != null)
        {
            // new(self, gameObject) —— 把 C# 的 GameObject 传给 Lua 实例
            object[] ret = newFunc.Call(classTable, gameObject);
            luaInstance = ret != null && ret.Length > 0 ? ret[0] as LuaTable : null;
        }
        if (luaInstance == null)
        {
            Debug.LogError($"创建 Lua 实例失败: {luaClassName}");
            return;
        }

        // 3. 缓存生命周期方法（必须缓存，不能每帧 Get）
        awakeFunc = luaInstance.Get<LuaFunction>("Awake");
        startFunc = luaInstance.Get<LuaFunction>("Start");
        updateFunc = luaInstance.Get<LuaFunction>("Update");
        onDestroyFunc = luaInstance.Get<LuaFunction>("OnDestroy");

        // 4. 调用 Lua 实例的 Awake（第一个参数固定为 self）
        awakeFunc?.Call(luaInstance);
    }

    void Start() => startFunc?.Call(luaInstance);
    void Update() => updateFunc?.Call(luaInstance);

    void OnDestroy()
    {
        onDestroyFunc?.Call(luaInstance);

        // 5. 必须释放所有 Lua 引用，否则 LuaTable/LuaFunction 会泄漏
        awakeFunc = startFunc = updateFunc = onDestroyFunc = null;
        luaInstance?.Dispose();
        luaInstance = null;
    }

    /// <summary>供 C# 侧主动调用 Lua 实例的方法</summary>
    public object[] CallMethod(string methodName, params object[] args)
    {
        if (luaInstance == null) return null;
        LuaFunction func = luaInstance.Get<LuaFunction>(methodName);
        if (func == null) return null;

        // 第一个参数固定为 self
        object[] allArgs = new object[args.Length + 1];
        allArgs[0] = luaInstance;
        System.Array.Copy(args, 0, allArgs, 1, args.Length);
        return func.Call(allArgs);
    }
}