using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 区域数据脚本对象，用于存储游戏区域信息及其包含的关卡数据
/// </summary>
[CreateAssetMenu(menuName = "Level Data/Areas", fileName = "New Area")]
public class AreaData : ScriptableObject
{
    /// <summary>
    /// 区域名称
    /// </summary>
    public string AreaName;

    /// <summary>
    /// 该区域包含的关卡数据列表
    /// </summary>
    public List<LevelData> Levels = new List<LevelData>();
}