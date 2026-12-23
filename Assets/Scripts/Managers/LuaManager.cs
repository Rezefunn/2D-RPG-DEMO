using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using XLua;

public class LuaManager
{
    public static LuaManager Instance { get; private set; }

    public LuaEnv LuaEnv { get; private set; }
    public int luaBehaviourCount;   // 计数所有的LuaBehaviour实例

    private Dictionary<string, byte[]> luaScripts = new Dictionary<string, byte[]>();

    public float lastGCTime;

    public bool IsReady { get; private set; }

    private LuaManager() { }

    public static void CreateInstance()
    {
        if (Instance != null) return;

        Instance = new LuaManager();
        Instance.Init();
    }

    // 每秒Tick一次，驱动Lua GC，在GameRoot.Update()调用
    public void UpdateTick()
    {
        if (!IsReady || LuaEnv == null) return;

        if (Time.time - lastGCTime > 1f)
        {
            LuaEnv.Tick();
            lastGCTime = Time.time;
        }
    }

    // LuaBehaviour销毁时调用尝试释放
    public void TryShutdown()
    {
        // 还有LuaBehaviour没被销毁则返回
        if (luaBehaviourCount > 0)
            return;

        Shutdown();
    }

    // 释放LuaManager
    private void Shutdown()
    {
        LuaEnv?.Dispose();
        LuaEnv = null;
        IsReady = false;
        Instance = null;
    }

    private void Init()
    {
        LuaEnv = new LuaEnv();
        LuaEnv.AddLoader(CustomLoader); //注册自定义加载器，不会马上调用CustomLoader()，当执行require()时才会调用CustomLoader()
    }

    public IEnumerator InitAsync()
    {
        yield return LoadLuaScripts();

        if (!luaScripts.ContainsKey("Main.lua"))
        {
            Debug.LogError("找不到 Main.lua，Lua初始化失败");
            yield break;
        }

        try
        {
            LuaEnv.DoString("require('Main')");
            IsReady = true;
            Debug.Log("Lua脚本初始化成功");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Lua初始化异常：{e}");
        }
    }

    // 返回Lua文件的字节
    private byte[] CustomLoader(ref string filepath)
    {
        Debug.Log("Loader 收到的filepath: " +  filepath);

        if (luaScripts.TryGetValue(filepath + ".lua", out byte[] bytes))
        {
            return bytes;
        }

        Debug.Log("找不到Lua脚本：" + filepath);
        return null;
    }

    // 从Addressables异步加载Lua脚本
    private IEnumerator LoadLuaScripts()
    {
        var handle = Addressables.LoadAssetsAsync<TextAsset>("LuaScripts", null);

        yield return handle;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            foreach (TextAsset asset in handle.Result)
            {
                luaScripts[asset.name] = asset.bytes;

                Debug.Log("Lua脚本加载成功：" + asset.name);
            }
        }

        else
        {
            Debug.Log("Lua脚本加载失败");
        }

        Addressables.Release(handle);
    }
}
