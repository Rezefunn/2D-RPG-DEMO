using System;
using System.IO;
using UnityEngine;
using XLua;
public class LuaManager : MonoBehaviour
{
    public static LuaManager instance { get; private set; }

    public LuaEnv luaEnv { get; private set; }

    public LuaTable playerStats { get; private set; }

    public LuaTable skeletonStats { get; private set; }

    public LuaTable redHoodStats { get; private set;  }

    public float lastGCTime;

    private LuaManager() { }

    public static void CreateInstance()
    {
        if (instance != null) return;

        instance = new LuaManager();
        instance.Init();

    }

    private void Init()
    {
        luaEnv = new LuaEnv();
        luaEnv.AddLoader((ref string filepath) =>
        {
            string path = Path.Combine(Application.streamingAssetsPath, "Lua", filepath.Replace('.', '/') + ".lua");

            if (File.Exists(path))
            {
                Debug.Log(filepath + " 脚本读取成功");
                return File.ReadAllBytes(path);
            }

            Debug.LogError(filepath + " 读取失败: " + path);
            return null;
        });

        LuaDoString();
        LuaRegister();
    }

    private void LuaDoString()
    {
        luaEnv.DoString("PlayerStats = require('PlayerStats')");
        luaEnv.DoString("SkeletonStats = require('SkeletonStats')");
        luaEnv.DoString("RedHoodStats = require('RedHoodStats')");
    }

    public void LuaRegister()
    {
        playerStats = luaEnv.Global.Get<LuaTable>("PlayerStats");
        skeletonStats = luaEnv.Global.Get<LuaTable>("SkeletonStats");
        redHoodStats = luaEnv.Global.Get<LuaTable>("RedHoodStats");
    }

    public void OnDestroy()
    {

        luaEnv?.Dispose();

        instance = null;
    }
}
