using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private GameManager gameManager;
    private GeneralManager generalManager;
    private Canvas canvas;
    private Text turnText;
    private Text phaseText;
    private Text objectiveText;
    private Text selectedUnitText;
    private Text selectedTitleText;
    private Text selectedFactionText;
    private Text gameOverText;
    private Text generalTitleText;
    private Text generalHintText;
    private Button endTurnButton;
    private GameObject gameOverPanel;
    private GameObject generalPanel;
    private Transform generalButtonRoot;
    private Unit generalTargetUnit;
    private Font defaultFont;
    private Sprite steelPanelSprite;

    private readonly Color ironBlack = new Color(0.055f, 0.065f, 0.075f, 0.96f);
    private readonly Color fieldGrey = new Color(0.18f, 0.21f, 0.22f, 0.96f);
    private readonly Color deepPanel = new Color(0.09f, 0.105f, 0.115f, 0.96f);
    private readonly Color brass = new Color(0.78f, 0.58f, 0.28f, 1f);
    private readonly Color brassDim = new Color(0.49f, 0.37f, 0.18f, 0.95f);
    private readonly Color paper = new Color(0.88f, 0.86f, 0.78f, 1f);
    private readonly Color mutedText = new Color(0.68f, 0.72f, 0.70f, 1f);
    private readonly Color alertRed = new Color(0.58f, 0.12f, 0.10f, 1f);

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
        if (turnText == null || phaseText == null || objectiveText == null)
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
        turnText.text = "回合 " + displayRound + " / " + gameManager.MaxRounds;
        phaseText.text = turnName;
        objectiveText.text = "目标：在 " + gameManager.MaxRounds + " 回合内占领华沙";

        if (endTurnButton != null)
        {
            endTurnButton.interactable = gameManager.CurrentTurn == TurnState.PlayerTurn;
        }
    }

    public void UpdateSelectedUnit(Unit unit)
    {
        if (selectedUnitText == null || selectedTitleText == null || selectedFactionText == null)
        {
            return;
        }

        if (unit == null)
        {
            selectedTitleText.text = "部队情报";
            selectedFactionText.text = "未选择";
            selectedUnitText.text = "点击德军单位查看状态。\n\n右键德军单位可以部署将领。";
            return;
        }

        int hpBonus = unit.AssignedGeneral != null ? unit.AssignedGeneral.HPBonus : 0;
        int attackBonus = unit.AssignedGeneral != null ? unit.AssignedGeneral.AttackBonus : 0;
        Tile currentTile = unit.GetCurrentTile();

        selectedTitleText.text = Tile.GetUnitTypeName(unit.UnitType);
        selectedFactionText.text = Tile.GetFactionName(unit.Faction);
        selectedUnitText.text =
            "地形        " + (currentTile != null ? Tile.GetTerrainTypeName(currentTile.TerrainType) : "未知") + "\n"
            + "生命        " + unit.CurrentHP + " / " + unit.MaxHP + (hpBonus > 0 ? "  +" + hpBonus : "") + "\n"
            + "攻击        " + unit.Attack + (attackBonus > 0 ? "  +" + attackBonus : "") + "\n"
            + "移动        " + unit.MoveRange + "\n"
            + "射程        " + unit.AttackRange + "\n"
            + "将领        " + (unit.AssignedGeneral != null ? unit.AssignedGeneral.DisplayName : "无") + "\n\n"
            + "行动        " + (unit.HasMoved ? "已移动" : "可移动") + " / " + (unit.HasAttacked ? "已攻击" : "可攻击");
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
        gameOverText.color = victory ? new Color(0.72f, 1f, 0.56f) : new Color(1f, 0.42f, 0.35f);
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
        scaler.referenceResolution = new Vector2(1600f, 900f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();
        EnsureEventSystem();

        CreateTopCommandBar(canvasObject.transform);
        CreateSelectedUnitPanel(canvasObject.transform);
        CreateGeneralPanel(canvasObject.transform);
        CreateGameOverPanel(canvasObject.transform);
    }

    private void CreateTopCommandBar(Transform parent)
    {
        GameObject topBar = CreatePanel("Figma Style Command Bar", parent, ironBlack, false, true);
        RectTransform topRect = topBar.GetComponent<RectTransform>();
        topRect.anchorMin = new Vector2(0f, 1f);
        topRect.anchorMax = new Vector2(1f, 1f);
        topRect.pivot = new Vector2(0.5f, 1f);
        topRect.anchoredPosition = Vector2.zero;
        topRect.sizeDelta = new Vector2(0f, 74f);

        Text title = CreateText("Operation Title", topBar.transform, "闪击波兰 1939", 23, paper, TextAnchor.MiddleLeft);
        RectTransform titleRect = title.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 0.5f);
        titleRect.anchorMax = new Vector2(0f, 0.5f);
        titleRect.pivot = new Vector2(0f, 0.5f);
        titleRect.anchoredPosition = new Vector2(24f, 14f);
        titleRect.sizeDelta = new Vector2(280f, 34f);

        Text subtitle = CreateText("Operation Subtitle", topBar.transform, "六边形回合制战棋原型", 12, mutedText, TextAnchor.MiddleLeft);
        RectTransform subtitleRect = subtitle.GetComponent<RectTransform>();
        subtitleRect.anchorMin = new Vector2(0f, 0.5f);
        subtitleRect.anchorMax = new Vector2(0f, 0.5f);
        subtitleRect.pivot = new Vector2(0f, 0.5f);
        subtitleRect.anchoredPosition = new Vector2(26f, -16f);
        subtitleRect.sizeDelta = new Vector2(280f, 24f);

        turnText = CreateStatusChip("Round Chip", topBar.transform, "回合 1 / 20", 320f, 0f, 136f);
        phaseText = CreateStatusChip("Phase Chip", topBar.transform, "玩家回合", 472f, 0f, 136f);
        objectiveText = CreateStatusChip("Objective Chip", topBar.transform, "目标：占领华沙", 624f, 0f, 330f);

        endTurnButton = CreateButton("End Turn Button", topBar.transform, "结束回合", true);
        RectTransform buttonRect = endTurnButton.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(1f, 0.5f);
        buttonRect.anchorMax = new Vector2(1f, 0.5f);
        buttonRect.pivot = new Vector2(1f, 0.5f);
        buttonRect.anchoredPosition = new Vector2(-24f, 0f);
        buttonRect.sizeDelta = new Vector2(138f, 42f);
        endTurnButton.onClick.AddListener(gameManager.EndPlayerTurn);

        CreateAccentLine(topBar.transform, brass, false, 3f);
    }

    private void CreateSelectedUnitPanel(Transform parent)
    {
        GameObject panel = CreatePanel("Selected Unit Panel", parent, deepPanel, true, true);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(1f, 0.5f);
        panelRect.anchorMax = new Vector2(1f, 0.5f);
        panelRect.pivot = new Vector2(1f, 0.5f);
        panelRect.anchoredPosition = new Vector2(-18f, -10f);
        panelRect.sizeDelta = new Vector2(306f, 356f);

        CreateAccentLine(panel.transform, brass, true, 4f);

        Text label = CreateText("Panel Label", panel.transform, "UNIT STATUS", 10, brass, TextAnchor.MiddleLeft);
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0f, 1f);
        labelRect.anchorMax = new Vector2(1f, 1f);
        labelRect.pivot = new Vector2(0.5f, 1f);
        labelRect.anchoredPosition = new Vector2(0f, -18f);
        labelRect.sizeDelta = new Vector2(-32f, 22f);

        selectedTitleText = CreateText("Selected Unit Title", panel.transform, "部队情报", 21, paper, TextAnchor.MiddleLeft);
        RectTransform titleRect = selectedTitleText.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -42f);
        titleRect.sizeDelta = new Vector2(-32f, 38f);

        selectedFactionText = CreateText("Selected Faction", panel.transform, "未选择", 13, mutedText, TextAnchor.MiddleLeft);
        RectTransform factionRect = selectedFactionText.GetComponent<RectTransform>();
        factionRect.anchorMin = new Vector2(0f, 1f);
        factionRect.anchorMax = new Vector2(1f, 1f);
        factionRect.pivot = new Vector2(0.5f, 1f);
        factionRect.anchoredPosition = new Vector2(0f, -78f);
        factionRect.sizeDelta = new Vector2(-32f, 24f);

        GameObject infoBox = CreatePanel("Selected Info Box", panel.transform, new Color(0.04f, 0.05f, 0.055f, 0.72f), false, false);
        RectTransform infoRect = infoBox.GetComponent<RectTransform>();
        infoRect.anchorMin = new Vector2(0f, 0f);
        infoRect.anchorMax = new Vector2(1f, 1f);
        infoRect.offsetMin = new Vector2(16f, 20f);
        infoRect.offsetMax = new Vector2(-16f, -112f);

        selectedUnitText = CreateText("Selected Unit Text", infoBox.transform, "点击德军单位查看状态。", 14, paper, TextAnchor.UpperLeft);
        RectTransform textRect = selectedUnitText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(18f, 16f);
        textRect.offsetMax = new Vector2(-18f, -16f);
    }

    private void CreateGeneralPanel(Transform parent)
    {
        generalPanel = CreatePanel("General Deployment Panel", parent, fieldGrey, true, true);
        RectTransform panelRect = generalPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 0.5f);
        panelRect.anchorMax = new Vector2(0f, 0.5f);
        panelRect.pivot = new Vector2(0f, 0.5f);
        panelRect.anchoredPosition = new Vector2(18f, -8f);
        panelRect.sizeDelta = new Vector2(456f, 498f);

        CreateAccentLine(generalPanel.transform, brass, true, 4f);

        generalTitleText = CreateText("General Title", generalPanel.transform, "部署将领", 21, paper, TextAnchor.MiddleLeft);
        RectTransform titleRect = generalTitleText.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -18f);
        titleRect.sizeDelta = new Vector2(-34f, 38f);

        generalHintText = CreateText("General Hint", generalPanel.transform, "选择适配兵种的将领，增益会按当前血量比例结算。", 12, mutedText, TextAnchor.MiddleLeft);
        RectTransform hintRect = generalHintText.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0f, 1f);
        hintRect.anchorMax = new Vector2(1f, 1f);
        hintRect.pivot = new Vector2(0.5f, 1f);
        hintRect.anchoredPosition = new Vector2(0f, -54f);
        hintRect.sizeDelta = new Vector2(-34f, 34f);

        GameObject rootObject = new GameObject("General Cards");
        rootObject.transform.SetParent(generalPanel.transform, false);
        RectTransform rootRect = rootObject.AddComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = new Vector2(18f, 18f);
        rootRect.offsetMax = new Vector2(-18f, -102f);
        generalButtonRoot = rootObject.transform;

        generalPanel.SetActive(false);
    }

    private void CreateGameOverPanel(Transform parent)
    {
        gameOverPanel = CreatePanel("Game Over Overlay", parent, new Color(0f, 0f, 0f, 0.72f), false, false);
        RectTransform overlayRect = gameOverPanel.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        GameObject resultCard = CreatePanel("Game Over Card", gameOverPanel.transform, ironBlack, true, true);
        RectTransform cardRect = resultCard.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.sizeDelta = new Vector2(560f, 190f);

        CreateAccentLine(resultCard.transform, brass, true, 4f);

        gameOverText = CreateText("Game Over Text", resultCard.transform, string.Empty, 32, paper, TextAnchor.MiddleCenter);
        RectTransform textRect = gameOverText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(22f, 18f);
        textRect.offsetMax = new Vector2(-22f, -18f);

        gameOverPanel.SetActive(false);
    }

    private Text CreateStatusChip(string name, Transform parent, string label, float x, float y, float width)
    {
        GameObject chip = CreatePanel(name, parent, new Color(0.12f, 0.14f, 0.15f, 0.88f), false, true);
        RectTransform chipRect = chip.GetComponent<RectTransform>();
        chipRect.anchorMin = new Vector2(0f, 0.5f);
        chipRect.anchorMax = new Vector2(0f, 0.5f);
        chipRect.pivot = new Vector2(0f, 0.5f);
        chipRect.anchoredPosition = new Vector2(x, y);
        chipRect.sizeDelta = new Vector2(width, 42f);

        Image chipImage = chip.GetComponent<Image>();
        chipImage.color = new Color(0.12f, 0.14f, 0.15f, 0.88f);

        Text text = CreateText("Label", chip.transform, label, 14, paper, TextAnchor.MiddleCenter);
        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 0f);
        textRect.offsetMax = new Vector2(-12f, 0f);
        return text;
    }

    private GameObject CreatePanel(string name, Transform parent, Color color, bool useSteelTexture, bool framed)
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

        if (framed)
        {
            Outline outline = panel.AddComponent<Outline>();
            outline.effectColor = new Color(0.01f, 0.012f, 0.014f, 0.95f);
            outline.effectDistance = new Vector2(2f, -2f);
            outline.useGraphicAlpha = true;

            Shadow shadow = panel.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.42f);
            shadow.effectDistance = new Vector2(3f, -3f);
            shadow.useGraphicAlpha = true;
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
        uiText.supportRichText = true;
        return uiText;
    }

    private Button CreateButton(string name, Transform parent, string label, bool primary)
    {
        Color normal = primary ? new Color(0.50f, 0.14f, 0.10f, 0.98f) : new Color(0.17f, 0.20f, 0.21f, 0.96f);
        GameObject buttonObject = CreatePanel(name, parent, normal, true, true);
        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonObject.GetComponent<Image>();

        ColorBlock colors = button.colors;
        colors.normalColor = normal;
        colors.highlightedColor = primary ? new Color(0.72f, 0.25f, 0.16f, 1f) : new Color(0.29f, 0.33f, 0.34f, 1f);
        colors.pressedColor = primary ? alertRed : new Color(0.08f, 0.10f, 0.11f, 1f);
        colors.disabledColor = new Color(0.23f, 0.25f, 0.26f, 0.66f);
        button.colors = colors;

        Text buttonText = CreateText("Label", buttonObject.transform, label, primary ? 16 : 12, paper, TextAnchor.MiddleCenter);
        RectTransform textRect = buttonText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(10f, 0f);
        textRect.offsetMax = new Vector2(-10f, 0f);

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

        float y = -4f;
        for (int i = 0; i < generalManager.PlayerGenerals.Count; i++)
        {
            GeneralDefinition general = generalManager.PlayerGenerals[i];
            string assignment = general.AssignedUnit != null ? "已部署：" + Tile.GetUnitTypeName(general.AssignedUnit.UnitType) : "可用";
            string label = general.DisplayName + "\n" + assignment
                + "   " + general.Specialty
                + "\n攻击 +" + general.AttackBonus + "    生命 +" + general.HPBonus;

            Button button = CreateButton("General_" + general.Id, generalButtonRoot, label, false);
            RectTransform rect = button.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, y);
            rect.sizeDelta = new Vector2(0f, 92f);

            Text labelText = button.GetComponentInChildren<Text>();
            labelText.fontSize = 12;
            labelText.alignment = TextAnchor.MiddleLeft;
            RectTransform labelRect = labelText.GetComponent<RectTransform>();
            labelRect.offsetMin = new Vector2(92f, 7f);
            labelRect.offsetMax = new Vector2(-12f, -7f);

            CreateGeneralPortrait(button.transform, general);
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

            y -= 100f;
        }

        if (generalTargetUnit.AssignedGeneral != null)
        {
            Button removeButton = CreateButton("Remove General", generalButtonRoot, "撤下当前将领", true);
            RectTransform rect = removeButton.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, y + 8f);
            rect.sizeDelta = new Vector2(0f, 48f);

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

    private void CreateGeneralPortrait(Transform parent, GeneralDefinition general)
    {
        Sprite portraitSprite = LoadResourceSprite(general != null ? general.PortraitResource : string.Empty);
        if (portraitSprite == null)
        {
            return;
        }

        GameObject frameObject = CreatePanel("Portrait Frame", parent, new Color(0.04f, 0.045f, 0.05f, 0.86f), false, true);
        RectTransform frameRect = frameObject.GetComponent<RectTransform>();
        frameRect.anchorMin = new Vector2(0f, 0.5f);
        frameRect.anchorMax = new Vector2(0f, 0.5f);
        frameRect.pivot = new Vector2(0f, 0.5f);
        frameRect.anchoredPosition = new Vector2(12f, 0f);
        frameRect.sizeDelta = new Vector2(70f, 70f);

        GameObject portraitObject = new GameObject("Portrait");
        portraitObject.transform.SetParent(frameObject.transform, false);

        RectTransform portraitRect = portraitObject.AddComponent<RectTransform>();
        portraitRect.anchorMin = Vector2.zero;
        portraitRect.anchorMax = Vector2.one;
        portraitRect.offsetMin = new Vector2(5f, 5f);
        portraitRect.offsetMax = new Vector2(-5f, -5f);

        Image portraitImage = portraitObject.AddComponent<Image>();
        portraitImage.sprite = portraitSprite;
        portraitImage.preserveAspect = true;
        portraitImage.raycastTarget = false;
    }

    private void CreateAccentLine(Transform parent, Color color, bool top, float height)
    {
        GameObject barObject = new GameObject("Brass Accent");
        barObject.transform.SetParent(parent, false);

        RectTransform barRect = barObject.AddComponent<RectTransform>();
        barRect.anchorMin = top ? new Vector2(0f, 1f) : new Vector2(0f, 0f);
        barRect.anchorMax = top ? new Vector2(1f, 1f) : new Vector2(1f, 0f);
        barRect.pivot = top ? new Vector2(0.5f, 1f) : new Vector2(0.5f, 0f);
        barRect.anchoredPosition = Vector2.zero;
        barRect.sizeDelta = new Vector2(0f, height);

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
