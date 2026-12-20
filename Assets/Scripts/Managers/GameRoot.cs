using System.Collections;
using UnityEngine;

public class GameRoot : MonoBehaviour
{
    private bool isGameReady;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        LuaManager.CreateInstance();
    }

    private IEnumerator Start()
    {
        // 等待 Lua 初始化
        yield return LuaManager.Instance.InitAsync();

        if (!LuaManager.Instance.IsReady)
        {
            Debug.LogError("Lua 初始化失败，游戏无法启动");
            yield break;
        }

        isGameReady = true;

        Debug.Log("Lua 初始化完成");
    }

    private void Update()
    {
        if (!isGameReady) return;

        LuaManager.Instance.UpdateTick();
    }

    private void OnDestroy()
    {
        isGameReady = false;

        if (LuaManager.Instance != null) 
            LuaManager.Instance.OnDestroy();
    }

}
