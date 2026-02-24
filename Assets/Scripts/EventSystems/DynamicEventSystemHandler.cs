using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 动态事件系统处理器，用于处理UI选择、导航和动画效果
/// </summary>
public class DynamicEventSystemHandler : MonoBehaviour
{
    [Header("References")] public List<Selectable> Selectables = new List<Selectable>();

    [Header("Controls")] [SerializeField] protected InputActionReference _navigateReference;

    [Header("Animations")] [SerializeField]
    protected float _selectedAnimationScale = 1.1f;

    [SerializeField] protected float _scaleDuration = 0.25f;

    [Header("Sounds")] [SerializeField] protected UnityEvent SoundEvent;

    protected Dictionary<Selectable, Vector3> _scales = new Dictionary<Selectable, Vector3>();
    protected Selectable _lastSelected;

    protected Tween _scaleUpTween;
    protected Tween _scaleDownTween;

    /// <summary>
    /// 当组件启用时调用，注册导航输入事件
    /// </summary>
    public virtual void OnEnable()
    {
        _navigateReference.action.performed += OnNavigate;
    }

    /// <summary>
    /// 延迟选择第一个可选择对象的协程
    /// </summary>
    /// <returns>等待一帧后设置第一个可选择对象为选中状态</returns>
    protected virtual IEnumerator SelectAfterDelay()
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(Selectables[0].gameObject);
    }

    /// <summary>
    /// 当组件禁用时调用，注销导航输入事件并停止所有动画
    /// </summary>
    public virtual void OnDisable()
    {
        _navigateReference.action.performed -= OnNavigate;

        _scaleUpTween.Kill(true);
        _scaleDownTween.Kill(true);
    }

    /// <summary>
    /// 为指定的可选择对象添加选择事件监听器
    /// </summary>
    /// <param name="selectable">要添加监听器的可选择对象</param>
    protected virtual void AddSelectionListeners(Selectable selectable)
    {
        //add listener
        EventTrigger trigger = selectable.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = selectable.gameObject.AddComponent<EventTrigger>();
        }

        //add SELECT event
        EventTrigger.Entry SelectEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.Select
        };
        SelectEntry.callback.AddListener(OnSelect);
        trigger.triggers.Add(SelectEntry);

        //add DESELECT event
        EventTrigger.Entry DeselectEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.Deselect
        };
        DeselectEntry.callback.AddListener(OnDeselect);
        trigger.triggers.Add(DeselectEntry);

        //add ONPOINTERENTER event
        EventTrigger.Entry PointerEnter = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter
        };
        PointerEnter.callback.AddListener(OnPointerEnter);
        trigger.triggers.Add(PointerEnter);

        //add ONPOINTEREXIT event
        EventTrigger.Entry PointerExit = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerExit
        };
        PointerExit.callback.AddListener(OnPointerExit);
        trigger.triggers.Add(PointerExit);
    }

    /// <summary>
    /// 处理选择事件，播放音效并执行缩放动画
    /// </summary>
    /// <param name="eventData">基础事件数据</param>
    public virtual void OnSelect(BaseEventData eventData)
    {
        SoundEvent?.Invoke();
        _lastSelected = eventData.selectedObject.GetComponent<Selectable>();

        Vector3 newScale = eventData.selectedObject.transform.localScale * _selectedAnimationScale;
        _scaleUpTween = eventData.selectedObject.transform.DOScale(newScale, _scaleDuration);
    }

    /// <summary>
    /// 处理取消选择事件，执行缩小动画回到原始尺寸
    /// </summary>
    /// <param name="eventData">基础事件数据</param>
    public virtual void OnDeselect(BaseEventData eventData)
    {
        Selectable sel = eventData.selectedObject.GetComponent<Selectable>();
        _scaleDownTween = eventData.selectedObject.transform.DOScale(_scales[sel], _scaleDuration);
    }

    /// <summary>
    /// 处理指针进入事件，设置当前选中的对象
    /// </summary>
    /// <param name="eventData">基础事件数据</param>
    public virtual void OnPointerEnter(BaseEventData eventData)
    {
        PointerEventData pointerEventData = eventData as PointerEventData;
        if (pointerEventData != null)
        {
            Selectable sel = pointerEventData.pointerEnter.GetComponentInParent<Selectable>();
            if (sel == null)
            {
                sel = pointerEventData.pointerEnter.GetComponentInChildren<Selectable>();
            }

            pointerEventData.selectedObject = sel.gameObject;
        }
    }

    /// <summary>
    /// 处理指针离开事件，清除当前选中的对象
    /// </summary>
    /// <param name="eventData">基础事件数据</param>
    public virtual void OnPointerExit(BaseEventData eventData)
    {
        PointerEventData pointerEventData = eventData as PointerEventData;
        if (pointerEventData != null)
        {
            pointerEventData.selectedObject = null;
        }
    }

    /// <summary>
    /// 处理导航输入事件，当没有选中对象时恢复上次选中的对象
    /// </summary>
    /// <param name="context">输入动作回调上下文</param>
    protected virtual void OnNavigate(InputAction.CallbackContext context)
    {
        if (EventSystem.current.currentSelectedGameObject == null && _lastSelected != null)
        {
            EventSystem.current.SetSelectedGameObject(_lastSelected.gameObject);
        }
    }

    #region Helper methods

    /// <summary>
    /// 添加一个可选择对象到列表中
    /// </summary>
    /// <param name="selectable">要添加的可选择对象</param>
    public void AddSelectable(Selectable selectable)
    {
        Selectables.Add(selectable);
    }

    /// <summary>
    /// 初始化所有可选择对象，为其添加事件监听器并记录初始缩放值
    /// </summary>
    public void InitSelectables()
    {
        foreach (var selectable in Selectables)
        {
            AddSelectionListeners(selectable);
            _scales.TryAdd(selectable, selectable.transform.localScale);
        }
    }

    /// <summary>
    /// 设置第一个可选择对象为选中状态（延迟一帧执行）
    /// </summary>
    public void SetFirstSelected()
    {
        StartCoroutine(SelectAfterDelay());
    }

    #endregion
}