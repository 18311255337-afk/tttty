using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private GameManager gameManager;
    private GeneralManager generalManager;
    private Canvas canvas;
    private Text turnText;
    private Text objectiveText;
    private Text selectedUnitText;
    private Text gameOverText;
    private Button endTurnButton;
    private GameObject gameOverPanel;
    private GameObject generalPanel;
    private Text generalTitleText;
    private Transform generalButtonRoot;
    private Unit generalTargetUnit;
    private Font defaultFont;
    private Sprite steelPanelSprite;

    public void Initialize(GameManager game, GeneralManager generals)
    {
        gameManager = game;
        generalManager = generals;
        defaultFont = LoadRuntimeFont();
        steelPanelSprite = LoadResourceSprite("UI/steel_panel");
        BuildUI();
        UpdateTurnInfo();
        UpdateSelectedUnit(null);
    }

    public void UpdateTurnInfo()
    {
        if (turnText == null || objectiveText == null)
        {
            return;
        }

        string turnName = "游戏结束";
        if (gameManager.CurrentTurn == TurnState.PlayerTurn)
        {
            turnName = "玩家回合";
        }
        else if (gameManager.CurrentTurn == TurnState.EnemyTurn)
        {
            turnName = "敌军回合";
        }

        int displayRound = Mathf.Min(gameManager.CurrentRound, gameManager.MaxRounds);
        turnText.text = "回合 " + displayRound + "/" + gameManager.MaxRounds + " | " + turnName;
        objectiveText.text = "目标：在 " + gameManager.MaxRounds + " 回合内占领华沙";

        if (endTurnButton != null)
        {
            endTurnButton.interactable = gameManager.CurrentTurn == TurnState.PlayerTurn;
        }
    }

    public void UpdateSelectedUnit(Unit unit)
    {
        if (selectedUnitText == null)
        {
            return;
        }

        if (unit == null)
        {
            selectedUnitText.text = "选中部队\n\n无";
            return;
        }

        int hpBonus = unit.AssignedGeneral != null ? unit.AssignedGeneral.HPBonus : 0;
        int attackBonus = unit.AssignedGeneral != null ? unit.AssignedGeneral.AttackBonus : 0;
        Tile currentTile = unit.GetCurrentTile();

        selectedUnitText.text =
            "选中部队\n\n"
            + "阵营：" + Tile.GetFactionName(unit.Faction) + "\n"
            + "兵种：" + Tile.GetUnitTypeName(unit.UnitType) + "\n"
            + "地形：" + (currentTile != null ? Tile.GetTerrainTypeName(currentTile.TerrainType) : "未知") + "\n"
            + "生命：" + unit.CurrentHP + "/" + unit.MaxHP + (hpBonus > 0 ? " (+" + hpBonus + ")" : "") + "\n"
            + "攻击：" + unit.Attack + (attackBonus > 0 ? " (+" + attackBonus + ")" : "") + "\n"
            + "移动范围：" + unit.MoveRange + "\n"
            + "攻击范围：" + unit.AttackRange + "\n\n"
            + "将领：" + (unit.AssignedGeneral != null ? unit.AssignedGeneral.DisplayName : "无") + "\n"
            + "已移动：" + (unit.HasMoved ? "是" : "否") + "\n"
            + "已攻击：" + (unit.HasAttacked ? "是" : "否");
    }

    public void ShowGeneralDeployment(Unit unit)
    {
        if (generalPanel == null || unit == null || unit.Faction != Faction.German)
        {
            return;
        }

        generalTargetUnit = unit;
        generalPanel.SetActive(true);
        RefreshGeneralButtons();
    }

    public void HideGeneralDeployment()
    {
        generalTargetUnit = null;
        if (generalPanel != null)
        {
            generalPanel.SetActive(false);
        }
    }

    public void ShowGameOver(string message, bool victory)
    {
        if (gameOverPanel == null || gameOverText == null)
        {
            return;
        }

        gameOverPanel.SetActive(true);
        gameOverText.text = message;
        gameOverText.color = victory ? new Color(0.35f, 1f, 0.45f) : new Color(1f, 0.28f, 0.28f);
    }

    private void BuildUI()
    {
        Transform oldCanvas = transform.Find("Prototype Canvas");
        if (oldCanvas != null)
        {
            if (Application.isPlaying)
            {
                Destroy(oldCanvas.gameObject);
            }
            else
            {
                DestroyImmediate(oldCanvas.gameObject);
            }
        }

        GameObject canvasObject = new GameObject("Prototype Canvas");
        canvasObject.transform.SetParent(transform);

        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();
        EnsureEventSystem();

        CreateTopBar(canvasObject.transform);
        CreateSelectedUnitPanel(canvasObject.transform);
        CreateGeneralPanel(canvasObject.transform);
        CreateGameOverPanel(canvasObject.transform);
    }

    private void CreateTopBar(Transform parent)
    {
        GameObject topBar = CreatePanel("Top Bar", parent, new Color(0.08f, 0.08f, 0.08f, 0.82f));
        RectTransform topRect = topBar.GetComponent<RectTransform>();
        topRect.anchorMin = new Vector2(0f, 1f);
        topRect.anchorMax = new Vector2(1f, 1f);
        topRect.pivot = new Vector2(0.5f, 1f);
        topRect.anchoredPosition = Vector2.zero;
        topRect.sizeDelta = new Vector2(0f, 58f);

        turnText = CreateText("Turn Text", topBar.transform, "回合 1/20 | 玩家回合", 20, Color.white, TextAnchor.MiddleLeft);
        RectTransform turnRect = turnText.GetComponent<RectTransform>();
        turnRect.anchorMin = new Vector2(0f, 0.5f);
        turnRect.anchorMax = new Vector2(0f, 0.5f);
        turnRect.pivot = new Vector2(0f, 0.5f);
        turnRect.anchoredPosition = new Vector2(16f, 10f);
        turnRect.sizeDelta = new Vector2(430f, 28f);

        objectiveText = CreateText("Objective Text", topBar.transform, "目标：在 20 回合内占领华沙", 15, new Color(0.88f, 0.88f, 0.88f), TextAnchor.MiddleLeft);
        RectTransform objectiveRect = objectiveText.GetComponent<RectTransform>();
        objectiveRect.anchorMin = new Vector2(0f, 0.5f);
        objectiveRect.anchorMax = new Vector2(0f, 0.5f);
        objectiveRect.pivot = new Vector2(0f, 0.5f);
        objectiveRect.anchoredPosition = new Vector2(16f, -14f);
        objectiveRect.sizeDelta = new Vector2(520f, 24f);

        endTurnButton = CreateButton("End Turn Button", topBar.transform, "结束回合");
        RectTransform buttonRect = endTurnButton.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(1f, 0.5f);
        buttonRect.anchorMax = new Vector2(1f, 0.5f);
        buttonRect.pivot = new Vector2(1f, 0.5f);
        buttonRect.anchoredPosition = new Vector2(-20f, 0f);
        buttonRect.sizeDelta = new Vector2(130f, 38f);
        endTurnButton.onClick.AddListener(gameManager.EndPlayerTurn);

        CreateAccentBar(topBar.transform, new Color(0.61f, 0.47f, 0.22f, 0.9f), false);
    }

    private void CreateSelectedUnitPanel(Transform parent)
    {
        GameObject panel = CreatePanel("Selected Unit Panel", parent, new Color(0.78f, 0.81f, 0.84f, 0.94f), true);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 0.5f);
        panelRect.anchorMax = new Vector2(1f, 0.5f);
        panelRect.pivot = new Vector2(1f, 0.5f);
        panelRect.anchoredPosition = new Vector2(-12f, -8f);
        panelRect.sizeDelta = new Vector2(250f, 272f);

        selectedUnitText = CreateText("Selected Unit Text", panel.transform, "选中部队\n\n无", 15, Color.white, TextAnchor.UpperLeft);
        RectTransform textRect = selectedUnitText.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0f, 0f);
        textRect.anchorMax = new Vector2(1f, 1f);
        textRect.offsetMin = new Vector2(18f, 18f);
        textRect.offsetMax = new Vector2(-18f, -18f);

        CreateAccentBar(panel.transform, new Color(0.61f, 0.47f, 0.22f, 0.9f), true);
    }

    private void CreateGeneralPanel(Transform parent)
    {
        generalPanel = CreatePanel("General Deployment Panel", parent, new Color(0.88f, 0.90f, 0.92f, 0.98f), true);
        RectTransform panelRect = generalPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 0.5f);
        panelRect.anchorMax = new Vector2(0f, 0.5f);
        panelRect.pivot = new Vector2(0f, 0.5f);
        panelRect.anchoredPosition = new Vector2(14f, -8f);
        panelRect.sizeDelta = new Vector2(390f, 420f);

        generalTitleText = CreateText("General Title", generalPanel.transform, "部署将领", 21, new Color(0.93f, 0.84f, 0.62f), TextAnchor.MiddleLeft);
        RectTransform titleRect = generalTitleText.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -13f);
        titleRect.sizeDelta = new Vector2(-30f, 38f);

        GameObject rootObject = new GameObject("General Buttons");
        rootObject.transform.SetParent(generalPanel.transform, false);
        RectTransform rootRect = rootObject.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = new Vector2(15f, 15f);
        rootRect.offsetMax = new Vector2(-15f, -62f);
        generalButtonRoot = rootObject.transform;

        CreateAccentBar(generalPanel.transform, new Color(0.61f, 0.47f, 0.22f, 0.95f), true);
        generalPanel.SetActive(false);
    }

    private void CreateGameOverPanel(Transform parent)
    {
        gameOverPanel = CreatePanel("Game Over Panel", parent, new Color(0f, 0f, 0f, 0.72f));
        RectTransform panelRect = gameOverPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        gameOverText = CreateText("Game Over Text", gameOverPanel.transform, string.Empty, 38, Color.white, TextAnchor.MiddleCenter);
        RectTransform textRect = gameOverText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        gameOverPanel.SetActive(false);
    }

    private GameObject CreatePanel(string name, Transform parent, Color color, bool useSteelTexture = false)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        panel.AddComponent<RectTransform>();

        Image image = panel.AddComponent<Image>();
        image.color = color;
        if (useSteelTexture && steelPanelSprite != null)
        {
            image.sprite = steelPanelSprite;
            image.type = Image.Type.Simple;
        }

        if (useSteelTexture)
        {
            Outline outline = panel.AddComponent<Outline>();
            outline.effectColor = new Color(0.16f, 0.18f, 0.19f, 0.95f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = true;
        }

        return panel;
    }

    private Text CreateText(string name, Transform parent, string text, int fontSize, Color color, TextAnchor anchor)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);
        textObject.AddComponent<RectTransform>();

        Text uiText = textObject.AddComponent<Text>();
        uiText.font = defaultFont;
        uiText.text = text;
        uiText.fontSize = fontSize;
        uiText.color = color;
        uiText.alignment = anchor;
        uiText.horizontalOverflow = HorizontalWrapMode.Wrap;
        uiText.verticalOverflow = VerticalWrapMode.Overflow;
        return uiText;
    }

    private Button CreateButton(string name, Transform parent, string label)
    {
        GameObject buttonObject = CreatePanel(name, parent, new Color(0.62f, 0.66f, 0.70f, 0.98f), true);
        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonObject.GetComponent<Image>();

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.62f, 0.66f, 0.70f, 0.98f);
        colors.highlightedColor = new Color(0.78f, 0.72f, 0.57f, 1f);
        colors.pressedColor = new Color(0.42f, 0.46f, 0.50f, 1f);
        colors.disabledColor = new Color(0.38f, 0.40f, 0.42f, 0.72f);
        button.colors = colors;

        Text buttonText = CreateText("Label", buttonObject.transform, label, 18, Color.white, TextAnchor.MiddleCenter);
        RectTransform textRect = buttonText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        return button;
    }

    private void RefreshGeneralButtons()
    {
        if (generalButtonRoot == null || generalTargetUnit == null)
        {
            return;
        }

        for (int i = generalButtonRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(generalButtonRoot.GetChild(i).gameObject);
        }

        generalTitleText.text = "部署将领：" + Tile.GetUnitTypeName(generalTargetUnit.UnitType);

        float y = -8f;
        for (int i = 0; i < generalManager.PlayerGenerals.Count; i++)
        {
            GeneralDefinition general = generalManager.PlayerGenerals[i];
            string assignment = general.AssignedUnit != null ? "已部署：" + Tile.GetUnitTypeName(general.AssignedUnit.UnitType) : "可用";
            string label = general.DisplayName + "  |  " + assignment
                + "\n" + general.Specialty
                + "\n攻击 +" + general.AttackBonus + "    生命 +" + general.HPBonus;

            Button button = CreateButton("General_" + general.Id, generalButtonRoot, label);
            RectTransform rect = button.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = new Vector2(0f, 82f);

            Text labelText = button.GetComponentInChildren<Text>();
            labelText.fontSize = 13;
            labelText.alignment = TextAnchor.MiddleLeft;
            RectTransform labelRect = labelText.GetComponent<RectTransform>();
            labelRect.offsetMin = new Vector2(82f, 5f);
            labelRect.offsetMax = new Vector2(-10f, -5f);

            CreateGeneralPortrait(button.transform, general.Id);
            button.interactable = general.IsCompatible(generalTargetUnit);

            GeneralDefinition capturedGeneral = general;
            Unit capturedUnit = generalTargetUnit;
            button.onClick.AddListener(delegate
            {
                if (generalManager.DeployGeneral(capturedGeneral, capturedUnit))
                {
                    UpdateSelectedUnit(capturedUnit);
                    HideGeneralDeployment();
                }
            });

            y -= 90f;
        }

        if (generalTargetUnit.AssignedGeneral != null)
        {
            Button removeButton = CreateButton("Remove General", generalButtonRoot, "撤下当前将领");
            RectTransform rect = removeButton.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = new Vector2(0f, 44f);

            Unit capturedUnit = generalTargetUnit;
            removeButton.onClick.AddListener(delegate
            {
                if (generalManager.RemoveGeneral(capturedUnit))
                {
                    UpdateSelectedUnit(capturedUnit);
                    HideGeneralDeployment();
                }
            });
        }
    }

    private void CreateGeneralPortrait(Transform parent, string generalId)
    {
        Sprite portraitSprite = LoadResourceSprite("GeneralPortraits/" + generalId);
        if (portraitSprite == null)
        {
            return;
        }

        GameObject portraitObject = new GameObject("Portrait");
        portraitObject.transform.SetParent(parent, false);

        RectTransform portraitRect = portraitObject.AddComponent<RectTransform>();
        portraitRect.anchorMin = new Vector2(0f, 0.5f);
        portraitRect.anchorMax = new Vector2(0f, 0.5f);
        portraitRect.pivot = new Vector2(0f, 0.5f);
        portraitRect.anchoredPosition = new Vector2(10f, 0f);
        portraitRect.sizeDelta = new Vector2(62f, 62f);

        Image portraitImage = portraitObject.AddComponent<Image>();
        portraitImage.sprite = portraitSprite;
        portraitImage.preserveAspect = true;
        portraitImage.raycastTarget = false;

        Outline outline = portraitObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.08f, 0.09f, 0.10f, 0.95f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
    }

    private void CreateAccentBar(Transform parent, Color color, bool top)
    {
        GameObject barObject = new GameObject("Brass Accent");
        barObject.transform.SetParent(parent, false);

        RectTransform barRect = barObject.AddComponent<RectTransform>();
        barRect.anchorMin = top ? new Vector2(0f, 1f) : new Vector2(0f, 0f);
        barRect.anchorMax = top ? new Vector2(1f, 1f) : new Vector2(1f, 0f);
        barRect.pivot = top ? new Vector2(0.5f, 1f) : new Vector2(0.5f, 0f);
        barRect.anchoredPosition = Vector2.zero;
        barRect.sizeDelta = new Vector2(0f, 2f);

        Image image = barObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
    }

    private Sprite LoadResourceSprite(string resourcePath)
    {
        Sprite sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite != null)
        {
            return sprite;
        }

        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
        {
            return null;
        }

        float pixelsPerUnit = Mathf.Max(texture.width, texture.height);
        return Sprite.Create(
            texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            pixelsPerUnit
        );
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current != null)
        {
            return;
        }

        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<StandaloneInputModule>();
    }

    private Font LoadRuntimeFont()
    {
        return PrototypeFonts.Chinese;
    }
}
