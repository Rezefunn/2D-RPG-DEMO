using UnityEngine;
using XLua;

public class LuaManager
{
    public static LuaManager Instance { get; private set; }

    public LuaEnv LuaEnv { get; private set; }

    public float lastGCTime;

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
        if (Time.time - lastGCTime > 1f)
        {
            LuaEnv.Tick();
            lastGCTime = Time.time;
        }
    }

    // 返回Lua文件的字节
    public byte[] CustomLoader(ref string filepath)
    {

        return null;
    }

    public void OnDestroy()
    {
        LuaEnv?.Dispose();
        Instance = null;
    }
    
    private void Init()
    {
        LuaEnv = new LuaEnv();
        LuaEnv.AddLoader(CustomLoader);
    }
}
