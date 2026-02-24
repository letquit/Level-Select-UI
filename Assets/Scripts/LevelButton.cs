using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 关卡按钮组件，用于显示和管理关卡选择界面中的按钮
/// </summary>
public class LevelButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _levelNameText;

    public LevelData LevelData { get; set; }

    private Button _button;

    private Image _image;

    public Color ReturnColor { get; set; }

    /// <summary>
    /// 初始化组件，在Awake阶段获取必要的组件引用
    /// </summary>
    private void Awake()
    {
        _button = GetComponent<Button>();
        _image = GetComponent<Image>();
        ReturnColor = Color.gray;
    }

    /// <summary>
    /// 设置关卡按钮的数据和状态
    /// </summary>
    /// <param name="level">关卡数据对象</param>
    /// <param name="isUnlocked">关卡是否已解锁</param>
    public void Setup(LevelData level, bool isUnlocked)
    {
        LevelData = level;
        _levelNameText.SetText(level.LevelID);

        _button.interactable = isUnlocked;

        // 根据关卡解锁状态设置按钮交互性和颜色
        if (isUnlocked)
        {
            _button.onClick.AddListener(LoadLevel);
            ReturnColor = Color.white;
            _image.color = ReturnColor;
        }
        else
        {
            ReturnColor = Color.gray;
            _image.color = ReturnColor;
        }
    }

    /// <summary>
    /// 解锁当前关卡按钮，使其可点击并加载对应场景
    /// </summary>
    public void Unlock()
    {
        _button.interactable = true;
        _button.onClick.AddListener(LoadLevel);
        ReturnColor = Color.white;
        _image.color = ReturnColor;
    }

    /// <summary>
    /// 加载当前关卡对应的场景
    /// </summary>
    private void LoadLevel()
    {
        SceneManager.LoadScene(LevelData.Scene);
    }
}