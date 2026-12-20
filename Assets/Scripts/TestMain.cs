using UnityEngine;
using XLua;

public class TestMain : MonoBehaviour
{
    private void Start()
    {
        LuaEnv luaEnv = new LuaEnv();
        luaEnv.DoString("CS.UnityEngine.Debug.Log('hello XLua')");
        luaEnv.Dispose();

        Debug.Log("Unity C#: hellow XLua");
    }
}
