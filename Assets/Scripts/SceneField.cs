using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// 自定义场景字段类，用于在Unity编辑器中方便地选择和管理场景
/// </summary>
[System.Serializable]
public class SceneField
{
    [SerializeField] private Object m_SceneAsset;

    [SerializeField] private string m_SceneName = "";

    /// <summary>
    /// 获取场景名称
    /// </summary>
    public string SceneName
    {
        get { return m_SceneName; }
    }

    /// <summary>
    /// 隐式类型转换操作符，将SceneField转换为字符串
    /// 使其能够与现有的Unity方法（如LoadLevel/LoadScene）兼容
    /// </summary>
    /// <param name="sceneField">要转换的SceneField对象</param>
    /// <returns>场景名称字符串</returns>
    public static implicit operator string(SceneField sceneField)
    {
        return sceneField.SceneName;
    }
}

#if UNITY_EDITOR
/// <summary>
/// SceneField类型的自定义属性绘制器，用于在Inspector中提供更好的场景选择界面
/// </summary>
[CustomPropertyDrawer(typeof(SceneField))]
public class SceneFieldPropertyDrawer : PropertyDrawer
{
    /// <summary>
    /// 绘制属性GUI的方法
    /// </summary>
    /// <param name="_position">属性绘制的位置矩形</param>
    /// <param name="_property">当前序列化属性</param>
    /// <param name="_label">属性标签</param>
    public override void OnGUI(Rect _position, SerializedProperty _property, GUIContent _label)
    {
        EditorGUI.BeginProperty(_position, GUIContent.none, _property);
        SerializedProperty sceneAsset = _property.FindPropertyRelative("m_SceneAsset");
        SerializedProperty sceneName = _property.FindPropertyRelative("m_SceneName");
        _position = EditorGUI.PrefixLabel(_position, GUIUtility.GetControlID(FocusType.Passive), _label);

        // 绘制场景对象选择框并更新场景名称
        if (sceneAsset != null)
        {
            sceneAsset.objectReferenceValue =
                EditorGUI.ObjectField(_position, sceneAsset.objectReferenceValue, typeof(SceneAsset), false);

            if (sceneAsset.objectReferenceValue != null)
            {
                sceneName.stringValue = (sceneAsset.objectReferenceValue as SceneAsset).name;
            }
        }

        EditorGUI.EndProperty();
    }
}
#endif