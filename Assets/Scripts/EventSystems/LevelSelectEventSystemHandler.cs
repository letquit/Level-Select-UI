using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 关卡选择事件系统处理器，继承自DynamicEventSystemHandler
/// 处理关卡选择界面中的指针进入、退出、选中和取消选中等事件
/// </summary>
public class LevelSelectEventSystemHandler : DynamicEventSystemHandler
{
    /// <summary>
    /// 可选择对象的图像组件
    /// </summary>
    private Image _selectableImage;

    /// <summary>
    /// 关卡按钮组件
    /// </summary>
    private LevelButton _levelButton;

    /// <summary>
    /// 关卡选择管理器
    /// </summary>
    private LevelSelectManager _levelSelectManager;

    /// <summary>
    /// 初始移动是否已完成标志
    /// </summary>
    private bool _initialMoveComplete;

    /// <summary>
    /// 初始化方法，在对象创建时调用
    /// 获取父级的关卡选择管理器组件
    /// </summary>
    private void Awake()
    {
        _levelSelectManager = GetComponentInParent<LevelSelectManager>();
    }

    /// <summary>
    /// 当指针进入可选择对象时触发的事件处理方法
    /// </summary>
    /// <param name="eventData">基础事件数据</param>
    public override void OnPointerEnter(BaseEventData eventData)
    {
    }

    /// <summary>
    /// 当指针离开可选择对象时触发的事件处理方法
    /// </summary>
    /// <param name="eventData">基础事件数据</param>
    public override void OnPointerExit(BaseEventData eventData)
    {
    }

    /// <summary>
    /// 当对象被选中时触发的事件处理方法
    /// 设置关卡标题文本，移动玩家到按钮位置，并更改选中对象的颜色
    /// </summary>
    /// <param name="eventData">基础事件数据</param>
    public override void OnSelect(BaseEventData eventData)
    {
        base.OnSelect(eventData);

        _selectableImage = eventData.selectedObject.GetComponent<Image>();
        _levelButton = eventData.selectedObject.GetComponent<LevelButton>();
        if (_levelButton != null)
        {
            // 设置关卡标题文本为当前关卡名称
            _levelSelectManager.LevelHeaderText.SetText(_levelButton.LevelData.LevelName);

            RectTransform rectTrans = eventData.selectedObject.GetComponent<RectTransform>();

            // 如果初始移动已完成，则移动玩家到按钮位置
            if (_initialMoveComplete)
                _levelSelectManager.MovePlayerToButton(_levelSelectManager.PlayerObj, rectTrans,
                    _levelSelectManager.WorldSpaceCanvasRect);

            _initialMoveComplete = true;

            // 将选中对象的颜色设置为红色
            if (_selectableImage != null)
            {
                _selectableImage.color = Color.red;
            }
        }
    }

    /// <summary>
    /// 当对象被取消选中时触发的事件处理方法
    /// 清空关卡标题文本，并恢复选中对象的原始颜色
    /// </summary>
    /// <param name="eventData">基础事件数据</param>
    public override void OnDeselect(BaseEventData eventData)
    {
        base.OnDeselect(eventData);

        if (_levelButton != null)
        {
            // 清空关卡标题文本
            _levelSelectManager.LevelHeaderText.SetText("");

            // 恢复选中对象的原始颜色
            if (_selectableImage != null)
            {
                _selectableImage.color = _levelButton.ReturnColor;
            }
        }
    }
}