using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 实现锯齿形布局的布局组组件，子元素在奇数行和偶数行采用相反的排列方向
/// </summary>
public class ZigzagLayoutGroup : LayoutGroup
{
    /// <summary>
    /// 每个子元素的尺寸大小
    /// </summary>
    public Vector2 cellSize = new Vector2(100f, 100f);

    /// <summary>
    /// 子元素之间的间距
    /// </summary>
    public Vector2 spacing = new Vector2(5f, 5f);

    /// <summary>
    /// 布局的列数
    /// </summary>
    public int columns = 4;

    /// <summary>
    /// 是否从左到右开始第一行的布局
    /// </summary>
    public bool startLeftToRight = true;

    /// <summary>
    /// 计算水平布局输入，确定布局所需的高度
    /// </summary>
    public override void CalculateLayoutInputHorizontal()
    {
        base.CalculateLayoutInputHorizontal();

        float width = rectTransform.rect.width;
        float height = rectTransform.rect.height;

        int rowCount = Mathf.CeilToInt(rectChildren.Count / (float)columns);
        float realHeight = (rowCount * cellSize.y) + ((rowCount - 1) * spacing.y) + padding.top + padding.bottom;

        SetLayoutInputForAxis(realHeight, realHeight, -1, 1);
    }

    /// <summary>
    /// 计算垂直布局输入，确定布局所需的高度
    /// </summary>
    public override void CalculateLayoutInputVertical()
    {
        int rowCount = Mathf.CeilToInt(rectChildren.Count / (float)columns);
        float realHeight = (rowCount * cellSize.y) + ((rowCount - 1) * spacing.y) + padding.top + padding.bottom;

        SetLayoutInputForAxis(realHeight, realHeight, -1, 1);
    }

    /// <summary>
    /// 设置子元素的水平布局位置
    /// </summary>
    public override void SetLayoutHorizontal()
    {
        SetChildrenAlongAxis(0);
    }

    /// <summary>
    /// 设置子元素的垂直布局位置
    /// </summary>
    public override void SetLayoutVertical()
    {
        SetChildrenAlongAxis(1);
    }

    /// <summary>
    /// 沿指定轴设置所有子元素的位置和尺寸
    /// </summary>
    /// <param name="axis">轴向，0表示水平轴，1表示垂直轴</param>
    private void SetChildrenAlongAxis(int axis)
    {
        for (int i = 0; i < rectChildren.Count; i++)
        {
            int rowIndex = i / columns;
            int columnIndex = i % columns;

            // 根据当前行号和起始方向决定该行的排列方向
            bool isLeftToRight = (rowIndex % 2 == 0) ? startLeftToRight : !startLeftToRight;
            if (!isLeftToRight)
            {
                columnIndex = columns - 1 - columnIndex;
            }

            RectTransform child = rectChildren[i];

            float xPos = padding.left + (cellSize.x + spacing.x) * columnIndex;
            float yPos = padding.top + (cellSize.y + spacing.y) * rowIndex;

            SetChildAlongAxis(child, 0, xPos, cellSize.x);
            SetChildAlongAxis(child, 1, yPos, cellSize.y);
        }
    }
}