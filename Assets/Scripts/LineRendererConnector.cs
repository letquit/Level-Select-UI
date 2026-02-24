using System;
using UnityEngine;

/// <summary>
/// 负责连接两个RectTransform位置并使用LineRenderer绘制连线的组件
/// </summary>
public class LineRendererConnector : MonoBehaviour
{
    /// <summary>
    /// 起始位置的RectTransform引用
    /// </summary>
    public RectTransform StartRectTrans { get; set; }

    /// <summary>
    /// 结束位置的RectTransform引用
    /// </summary>
    public RectTransform EndRectTrans { get; set; }

    private LineRenderer _lineRenderer;
    private Camera _camera;

    /// <summary>
    /// 组件唤醒时初始化LineRenderer和相机引用
    /// </summary>
    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _camera = Camera.main;
    }

    /// <summary>
    /// 更新线条的位置，使其连接起始和结束的RectTransform位置
    /// </summary>
    public void UpdateLinePosition()
    {
        Vector3 startWorldPos = GetWorldPosition(StartRectTrans);
        Vector3 endWorldPos = GetWorldPosition(EndRectTrans);

        _lineRenderer.positionCount = 2;
        _lineRenderer.SetPosition(0, startWorldPos);
        _lineRenderer.SetPosition(1, endWorldPos);
    }

    /// <summary>
    /// 将RectTransform位置转换为世界坐标位置
    /// </summary>
    /// <param name="rectTransform">要转换的RectTransform</param>
    /// <returns>对应的世界坐标位置</returns>
    private Vector3 GetWorldPosition(RectTransform rectTransform)
    {
        // 将RectTransform的世界位置转换为屏幕坐标点
        Vector3 screenPoint = RectTransformUtility.WorldToScreenPoint(_camera, rectTransform.position);

        // 将屏幕坐标点转换回世界坐标，使用相机近裁剪面作为Z轴深度
        return _camera.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, _camera.nearClipPlane));
    }
}