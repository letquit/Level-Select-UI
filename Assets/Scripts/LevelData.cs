using UnityEngine;

/// <summary>
/// 关卡数据脚本对象类，用于存储和管理关卡相关信息
/// </summary>
[CreateAssetMenu(menuName = "Level Data/Levels", fileName = "New Level")]
public class LevelData : ScriptableObject
{
    /// <summary>
    /// 关卡统计信息头标签
    /// </summary>
    [Header("Level Stats")] public string LevelID;

    /// <summary>
    /// 是否默认解锁（用于起始关卡）
    /// </summary>
    [Tooltip("For Starting Levels")] public bool IsUnlockedByDefault;

    /// <summary>
    /// 关卡场景引用
    /// </summary>
    public SceneField Scene;

    /// <summary>
    /// 关卡显示信息头标签
    /// </summary>
    [Header("Level Display Information")]
    /// <summary>
    /// 关卡名称
    /// </summary>
    public string LevelName;

    /// <summary>
    /// 关卡按钮对象属性，用于UI显示
    /// </summary>
    public GameObject LevelButtonObj { get; set; }
}