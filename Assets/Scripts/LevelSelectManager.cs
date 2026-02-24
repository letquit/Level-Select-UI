using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 关卡选择管理器，负责创建和管理关卡选择界面中的按钮、连线、玩家位置等元素
/// </summary>
public class LevelSelectManager : MonoBehaviour
{
    /// <summary>
    /// 关卡按钮的父级Transform
    /// </summary>
    public Transform LevelParent;

    /// <summary>
    /// 关卡按钮预制体
    /// </summary>
    public GameObject LevelButtonPrefab;

    /// <summary>
    /// 连线渲染器预制体
    /// </summary>
    public LineRenderer LinePrefab;

    /// <summary>
    /// 区域标题文本组件
    /// </summary>
    public TextMeshProUGUI AreaHeaderText;

    /// <summary>
    /// 关卡标题文本组件
    /// </summary>
    public TextMeshProUGUI LevelHeaderText;

    /// <summary>
    /// 当前区域数据
    /// </summary>
    public AreaData CurrentArea;

    [Header("Player References")]
    /// <summary>
    /// 玩家UI预制体
    /// </summary>
    public GameObject PlayerUIPrefab;

    /// <summary>
    /// 世界空间画布RectTransform
    /// </summary>
    public RectTransform WorldSpaceCanvasRect;

    /// <summary>
    /// 每个关卡的玩家位置偏移量
    /// </summary>
    public Vector2 PlayerPositionOffsetPerLevel = new Vector2(0.02f, -0.5f);

    /// <summary>
    /// 已解锁关卡ID集合
    /// </summary>
    public HashSet<string> UnlockedLevelIDs = new HashSet<string>();

    private LevelSelectEventSystemHandler _eventSystemHandler;

    private Camera _camera;

    /// <summary>
    /// 按钮对象列表
    /// </summary>
    private List<GameObject> _buttonObjects = new List<GameObject>();

    /// <summary>
    /// 按钮位置字典，存储按钮对象与其世界坐标位置的映射关系
    /// </summary>
    private Dictionary<GameObject, Vector3> _buttonLocations = new Dictionary<GameObject, Vector3>();

    /// <summary>
    /// 玩家对象属性
    /// </summary>
    public GameObject PlayerObj { get; set; }

    /// <summary>
    /// 玩家是否面向右侧
    /// </summary>
    private bool _playerIsFacingRight;

    /// <summary>
    /// 初始化方法，在对象被创建时调用
    /// </summary>
    private void Awake()
    {
        _camera = Camera.main;
        _eventSystemHandler = GetComponentInChildren<LevelSelectEventSystemHandler>(true);
    }

    /// <summary>
    /// 开始方法，在Awake后调用，用于初始化界面
    /// </summary>
    private void Start()
    {
        AssignAreaText();
        LoadUnlockedLevels();
        CreateLevelButtons();
    }

    /// <summary>
    /// 分配区域文本到UI组件
    /// </summary>
    private void AssignAreaText()
    {
        AreaHeaderText.SetText(CurrentArea.AreaName);
    }

    /// <summary>
    /// 加载默认解锁的关卡
    /// </summary>
    private void LoadUnlockedLevels()
    {
        foreach (var level in CurrentArea.Levels)
        {
            if (level.IsUnlockedByDefault)
            {
                UnlockedLevelIDs.Add(level.LevelID);
            }
        }
    }

    /// <summary>
    /// 创建关卡按钮并设置相关组件
    /// </summary>
    private void CreateLevelButtons()
    {
        for (int i = 0; i < CurrentArea.Levels.Count; i++)
        {
            GameObject buttonGO = Instantiate(LevelButtonPrefab, LevelParent);
            _buttonObjects.Add(buttonGO);

            RectTransform buttonRect = buttonGO.GetComponent<RectTransform>();

            buttonGO.name = CurrentArea.Levels[i].LevelID;

            CurrentArea.Levels[i].LevelButtonObj = buttonGO;

            LevelButton levelButton = buttonGO.GetComponent<LevelButton>();
            levelButton.Setup(CurrentArea.Levels[i], UnlockedLevelIDs.Contains(CurrentArea.Levels[i].LevelID));

            // populate the selectables for the event system
            Selectable selectable = buttonGO.GetComponent<Selectable>();
            _eventSystemHandler.AddSelectable(selectable);

            StartCoroutine(AddLocationAfterDelay(buttonGO, buttonRect));

            if (i > 0)
            {
                LineRenderer line = Instantiate(LinePrefab, LevelParent);

                line.transform.SetSiblingIndex(0);
                LineRendererConnector lineConnector = line.GetComponent<LineRendererConnector>();
                lineConnector.StartRectTrans = CurrentArea.Levels[i - 1].LevelButtonObj.GetComponent<RectTransform>();
                lineConnector.EndRectTrans = buttonGO.GetComponent<RectTransform>();

                StartCoroutine(DelayedLineSetup(lineConnector));
            }
            else
            {
                StartCoroutine(SpawnInPlayerAfterDelay(buttonRect, WorldSpaceCanvasRect));
            }
        }

        StartCoroutine(SetupButtonNavigation());

        LevelParent.gameObject.SetActive(true);
        _eventSystemHandler.InitSelectables();
        _eventSystemHandler.SetFirstSelected();
    }

    /// <summary>
    /// 延迟添加按钮位置信息到字典中
    /// </summary>
    /// <param name="buttonGo">按钮游戏对象</param>
    /// <param name="buttonRect">按钮的RectTransform组件</param>
    /// <returns>协程等待</returns>
    private IEnumerator AddLocationAfterDelay(GameObject buttonGo, RectTransform buttonRect)
    {
        yield return null;
        Vector2 buttonScreenPoint = RectTransformUtility.WorldToScreenPoint(_camera, buttonRect.position);
        Vector3 buttonWorldPos =
            _camera.ScreenToWorldPoint(new Vector3(buttonScreenPoint.x, buttonScreenPoint.y, _camera.nearClipPlane));
        _buttonLocations.Add(buttonGo, buttonWorldPos);
    }

    /// <summary>
    /// 延迟设置连线位置
    /// </summary>
    /// <param name="lineConnector">连线连接器组件</param>
    /// <returns>协程等待</returns>
    private IEnumerator DelayedLineSetup(LineRendererConnector lineConnector)
    {
        yield return null;
        lineConnector.UpdateLinePosition();
    }

    #region Navigation

    /// <summary>
    /// 设置按钮导航系统，建立相邻按钮之间的导航关系
    /// </summary>
    /// <returns>协程等待</returns>
    private IEnumerator SetupButtonNavigation()
    {
        yield return null;

        for (int i = 0; i < _buttonObjects.Count; i++)
        {
            GameObject currentButton = _buttonObjects[i];
            Vector3 currentPos = _buttonLocations[currentButton];
            Selectable currentSelectable = currentButton.GetComponent<Selectable>();
            Navigation nav = new Navigation { mode = Navigation.Mode.Explicit };

            // check if previous button exists
            if (i > 0 && UnlockedLevelIDs.Contains(CurrentArea.Levels[i].LevelID))
            {
                GameObject prevButton = _buttonObjects[i - 1];
                Vector3 prevPos = _buttonLocations[prevButton];
                Vector3 dirToPrev = (prevPos - currentPos).normalized;

                if (Vector3.Dot(dirToPrev, Vector3.right) > 0.7f)
                    nav.selectOnRight = prevButton.GetComponent<Selectable>();
                else if (Vector3.Dot(dirToPrev, Vector3.left) > 0.7f)
                    nav.selectOnLeft = prevButton.GetComponent<Selectable>();
                else if (Vector3.Dot(dirToPrev, Vector3.up) > 0.7f)
                    nav.selectOnUp = prevButton.GetComponent<Selectable>();
                else if (Vector3.Dot(dirToPrev, Vector3.down) > 0.7f)
                    nav.selectOnDown = prevButton.GetComponent<Selectable>();
            }

            // check if future button exists
            if (i < _buttonObjects.Count - 1 && UnlockedLevelIDs.Contains(CurrentArea.Levels[i + 1].LevelID))
            {
                GameObject nextButton = _buttonObjects[i + 1];
                Vector3 nextPos = _buttonLocations[nextButton];
                Vector3 dirToNext = (nextPos - currentPos).normalized;

                if (Vector3.Dot(dirToNext, Vector3.right) > 0.7f)
                    nav.selectOnRight = nextButton.GetComponent<Selectable>();
                else if (Vector3.Dot(dirToNext, Vector3.left) > 0.7f)
                    nav.selectOnLeft = nextButton.GetComponent<Selectable>();
                else if (Vector3.Dot(dirToNext, Vector3.up) > 0.7f)
                    nav.selectOnUp = nextButton.GetComponent<Selectable>();
                else if (Vector3.Dot(dirToNext, Vector3.down) > 0.7f)
                    nav.selectOnDown = nextButton.GetComponent<Selectable>();
            }

            currentSelectable.navigation = nav;
        }
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// 解锁指定关卡
    /// </summary>
    /// <param name="levelID">关卡ID</param>
    /// <param name="levelButton">关卡按钮组件</param>
    public void UnlockLevel(string levelID, LevelButton levelButton)
    {
        UnlockedLevelIDs.Add(levelID);
        levelButton.Unlock();
        StartCoroutine(SetupButtonNavigation());
    }

    /// <summary>
    /// 测试关卡解锁功能的上下文菜单方法
    /// </summary>
    [ContextMenu("Test Level Unlock")]
    public void UnlockLevelTwoExample()
    {
        LevelButton levelButton = _buttonObjects[1].GetComponent<LevelButton>();
        string levelToUnlock = levelButton.LevelData.LevelID;
        UnlockLevel(levelToUnlock, levelButton);
    }

    #endregion

    #region Player

    /// <summary>
    /// 延迟生成玩家对象
    /// </summary>
    /// <param name="screenSpaceButton">屏幕空间按钮RectTransform</param>
    /// <param name="worldSpaceCanvas">世界空间画布RectTransform</param>
    /// <returns>协程等待</returns>
    private IEnumerator SpawnInPlayerAfterDelay(RectTransform screenSpaceButton, RectTransform worldSpaceCanvas)
    {
        yield return null;
        SpawnInPlayer(screenSpaceButton, worldSpaceCanvas);
    }

    /// <summary>
    /// 在指定位置生成玩家对象
    /// </summary>
    /// <param name="screenSpaceUIObject">屏幕空间UI对象的RectTransform</param>
    /// <param name="worldSpaceUIObject">世界空间UI对象的RectTransform</param>
    private void SpawnInPlayer(RectTransform screenSpaceUIObject, RectTransform worldSpaceUIObject)
    {
        _playerIsFacingRight = true;
        PlayerObj = Instantiate(PlayerUIPrefab, worldSpaceUIObject);

        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(_camera, screenSpaceUIObject.position);
        Vector3 worldPosition =
            _camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, _camera.nearClipPlane));
        worldPosition.z = worldSpaceUIObject.position.z;

        Vector3 offsetPosition = worldPosition + (Vector3)PlayerPositionOffsetPerLevel;

        PlayerObj.transform.position = offsetPosition;

        if (_buttonObjects.Count > 1)
        {
            Vector2 secondScreenPoint =
                RectTransformUtility.WorldToScreenPoint(_camera,
                    _buttonObjects[1].GetComponent<RectTransform>().position);
            Vector3 secondWorldPoint =
                _camera.ScreenToWorldPoint(new Vector3(secondScreenPoint.x, secondScreenPoint.y,
                    _camera.nearClipPlane));
            secondWorldPoint.z = worldSpaceUIObject.position.z;

            CheckForRightOrLeftTurn(PlayerObj, ref _playerIsFacingRight, secondWorldPoint);
        }
    }

    /// <summary>
    /// 检查玩家是否需要转向
    /// </summary>
    /// <param name="player">玩家游戏对象</param>
    /// <param name="isFacingRight">玩家当前朝向引用</param>
    /// <param name="targetWorldPosition">目标世界位置</param>
    private void CheckForRightOrLeftTurn(GameObject player, ref bool isFacingRight, Vector3 targetWorldPosition)
    {
        if (isFacingRight)
        {
            if (targetWorldPosition.x < player.transform.position.x)
            {
                player.transform.Rotate(0f, 180f, 0f);
                isFacingRight = false;
            }
        }
        else
        {
            if (targetWorldPosition.x > player.transform.position.x)
            {
                player.transform.Rotate(0f, -180f, 0f);
                isFacingRight = true;
            }
        }
    }

    /// <summary>
    /// 移动玩家到指定按钮位置
    /// </summary>
    /// <param name="playerUI">玩家UI对象</param>
    /// <param name="targetButton">目标按钮的RectTransform</param>
    /// <param name="worldSpaceUIObject">世界空间UI对象的RectTransform</param>
    public void MovePlayerToButton(GameObject playerUI, RectTransform targetButton, RectTransform worldSpaceUIObject)
    {
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(_camera, targetButton.position);
        Vector3 worldPosition =
            _camera.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, _camera.nearClipPlane));
        worldPosition.z = worldSpaceUIObject.position.z;

        Vector3 endPositon = worldPosition + (Vector3)PlayerPositionOffsetPerLevel;

        CheckForRightOrLeftTurn(playerUI, ref _playerIsFacingRight, worldPosition);

        playerUI.transform.DOMove(endPositon, 0.11f);
    }

    #endregion
}