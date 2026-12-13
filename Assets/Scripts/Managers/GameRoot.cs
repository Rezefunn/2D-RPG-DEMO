using UnityEngine;

public class GameRoot : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        LuaManager.CreateInstance();
    }

    private void Start()
    {
    }

    private void OnDestroy()
    {
        LuaManager.instance.OnDestroy();
    }

}
