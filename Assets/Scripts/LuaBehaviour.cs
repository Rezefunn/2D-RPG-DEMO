// LuaBehaviour.cs
using System;
using System.Collections;
using UnityEngine;
using XLua;

[LuaCallCSharp]
public class LuaBehaviour : MonoBehaviour
{
    public string luaClassName; // 对应 Lua 侧的类名

    private LuaTable luaInstance;       // Lua 侧的实例表（面向对象中的 this）
    private LuaFunction awakeFunc;
    private LuaFunction startFunc;
    private LuaFunction updateFunc;
    private LuaFunction onDestroyFunc;

    private LuaEnv LuaEnv => LuaManager.Instance.LuaEnv;

    IEnumerator Start()
    {
        while (LuaManager.Instance == null || !LuaManager.Instance.IsReady)
        {
            yield return null;
        }

        InitLuaInstance();

        if (luaInstance == null) yield break;

        // 执行Lua侧的Awake
        awakeFunc?.Call(luaInstance);
        // 执行Lua侧的Start
        startFunc?.Call(luaInstance);
    }

    // 初始化Lua脚本
    private void InitLuaInstance()
    {
        if (string.IsNullOrEmpty(luaClassName)) return;

        if (LuaManager.Instance != null)
            LuaManager.Instance.luaBehaviourCount++;

        // 从 Lua 全局表获取“类”
        LuaTable classTable = LuaEnv.Global.Get<LuaTable>(luaClassName);

        // Lua 全局表没有则通过 require 获取“类”
        if (classTable == null)
        {
            object[] result = LuaEnv.DoString($"return require('{luaClassName}')");

            classTable = result != null && result.Length > 0 ? result[0] as LuaTable : null;
        }

        if (classTable == null)
        {
            Debug.LogError($"Lua 类不存在: {luaClassName}");
            return;
        }

        // 调用类的 new 方法创建实例
        LuaFunction newFunc = classTable.Get<LuaFunction>("new");
        if (newFunc != null)
        {
            try
            {
                // new(self, gameObject) —— 把 C# 的 GameObject 传给 Lua 实例
                object[] ret = newFunc.Call(classTable, gameObject);
                luaInstance = ret != null && ret.Length > 0 ? ret[0] as LuaTable : null;
            }
            finally
            {
                // 释放newFunc和classTable在C#的引用
                newFunc.Dispose();
                classTable.Dispose();
            }
        }
        else
        {
            classTable.Dispose();
            Debug.LogError($"调用 Lua 类的 new 方法失败: {luaClassName}");
        }

        if (luaInstance == null)
        {
            Debug.LogError($"创建 Lua 实例失败: {luaClassName}");
            return;
        }

        // 缓存生命周期方法（必须缓存，不能每帧 Get）
        awakeFunc = luaInstance.Get<LuaFunction>("Awake");
        startFunc = luaInstance.Get<LuaFunction>("Start");
        updateFunc = luaInstance.Get<LuaFunction>("Update");
        onDestroyFunc = luaInstance.Get<LuaFunction>("OnDestroy");
    }

    void Update()
    {
        if (luaInstance == null) return;

        updateFunc?.Call(luaInstance);
    }

    void OnDestroy()
    {
        if (luaInstance == null) return;

        onDestroyFunc?.Call(luaInstance);

        // 释放所有 Lua 引用，否则 LuaTable/LuaFunction 会泄漏
        awakeFunc?.Dispose();
        startFunc?.Dispose();
        updateFunc?.Dispose();
        onDestroyFunc?.Dispose();
        luaInstance?.Dispose();

        awakeFunc = startFunc = updateFunc = onDestroyFunc = null;
        luaInstance = null;

        LuaManager.Instance.luaBehaviourCount--;
        LuaManager.Instance.TryShutdown();
    }

    /// <summary>供 C# 侧主动调用 Lua 实例的方法</summary>
    public object[] CallMethod(string methodName, params object[] args)
    {
        if (luaInstance == null) return null;
        LuaFunction func = luaInstance.Get<LuaFunction>(methodName);
        if (func == null) return null;

        try
        {
            object[] allArgs = new object[args.Length + 1];
            allArgs[0] = luaInstance;

            // 讲args数组从0开始的参数复制到allArgs数组从1开始的参数
            Array.Copy(args, 0, allArgs, 1, args.Length);

            return func.Call(allArgs);
        }
        finally
        {
            func.Dispose();
        }

    }
}