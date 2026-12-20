using System;
using System.Collections.Generic;
using UnityEngine;
using XLua;

public static class XLuaConfig
{
    [LuaCallCSharp]
    public static List<Type> LuaCallCSharp = new List<Type>()
{
    // Unity 基础
    typeof(UnityEngine.Object),
    typeof(GameObject),
    typeof(Component),
    typeof(Transform),
    typeof(RectTransform),
    typeof(MonoBehaviour),
    typeof(Coroutine),
    typeof(Type),                    // typeof(CS.UnityEngine.Rigidbody2D) 用

    // 协程等待
    typeof(WaitForSeconds),
    typeof(WaitForSecondsRealtime),
    typeof(WaitForEndOfFrame),
    typeof(YieldInstruction),

    // 状态机/实体里会用到的
    typeof(Animator),
    typeof(Rigidbody2D),
    typeof(SpriteRenderer),
    typeof(Collider2D),
    typeof(CapsuleCollider2D),
    typeof(BoxCollider2D),
    typeof(Physics2D),
    typeof(RaycastHit2D),
    typeof(Input),
    typeof(KeyCode),

    // 数学/调试
    typeof(Debug),
    typeof(Time),
    typeof(Mathf),
    typeof(Vector2),
    typeof(Vector3),
    typeof(Color),
    typeof(Quaternion),

    // UI（迁 UI_HealthBar 时）
    typeof(UnityEngine.UI.Slider),
    typeof(UnityEngine.UI.Image),

    // 项目自身
    typeof(LuaBehaviour),
};

    [CSharpCallLua]
    public static List<Type> CSharpCallLua = new List<Type>()
{
    typeof(System.Collections.IEnumerator),   // util.cs_generator / 协程必需
    typeof(System.Action),                    // onFlipped、onHealthChanged 这类 Lua 回调
    typeof(System.Action<int>),
    typeof(UnityEngine.Events.UnityAction),   // Button/UnityEvent 用 Lua 函数监听时
};
}
