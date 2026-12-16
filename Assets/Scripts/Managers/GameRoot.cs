using UnityEngine;

public class GameRoot : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        LuaManager.CreateInstance();
    }

    private void Update()
    {
        LuaManager.Instance.UpdateTick();
    }

    private void OnDestroy()
    {
        LuaManager.Instance.OnDestroy();
    }

}
