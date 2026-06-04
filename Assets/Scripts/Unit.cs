using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Unit : MonoBehaviour
{
    public Faction Faction { get; private set; }
    public UnitType UnitType { get; private set; }
    public Vector2Int GridPosition { get; private set; }

    public int MaxHP { get; private set; }
    public int CurrentHP { get; private set; }
    public int Attack { get; private set; }
    public int MoveRange { get; private set; }
    public int AttackRange { get; private set; }
    public int BaseMaxHP { get; private set; }
    public int BaseAttack { get; private set; }
    public GeneralDefinition AssignedGeneral { get; private set; }

    public bool HasMoved { get; set; }
    public bool HasAttacked { get; set; }
    public bool IsAlive { get { return CurrentHP > 0; } }

    private GridManager gridManager;
    private SpriteRenderer spriteRenderer;
    private TextMesh statusLabel;
    private GameObject selectionRing;
    private GameObject generalMarker;
    private SpriteRenderer healthBarBackRenderer;
    private SpriteRenderer healthBarFillRenderer;
    private SpriteRenderer factionIconRenderer;
    private SpriteRenderer generalPortraitRenderer;

    private const float HealthBarWidth = 0.54f;

    // Units use AI-generated models when available and keep code-generated fallbacks.
    public void Initialize(UnitType unitType, Faction faction, Vector2Int gridPosition, GridManager grid)
    {
        UnitType = unitType;
        Faction = faction;
        gridManager = grid;

        ApplyStats(unitType);
        CurrentHP = MaxHP;
        HasMoved = false;
        HasAttacked = false;

        CreateVisuals();
        SetGridPosition(gridPosition);
        RefreshStatusVisuals();
    }

    public void SetGridPosition(Vector2Int gridPosition)
    {
        GridPosition = gridPosition;
        transform.position = gridManager.GridToWorld(gridPosition) + new Vector3(0f, 0f, -0.15f);
    }

    public void ResetActions()
    {
        HasMoved = false;
        HasAttacked = false;
    }

    public void SetSelected(bool selected)
    {
        if (selectionRing != null)
        {
            selectionRing.SetActive(selected);
        }
    }

    public void TakeDamage(int damage)
    {
        CurrentHP = Mathf.Max(0, CurrentHP - damage);
        RefreshStatusVisuals();
    }

    public void AssignGeneral(GeneralDefinition general)
    {
        float healthRatio = MaxHP > 0 ? CurrentHP / (float)MaxHP : 1f;
        AssignedGeneral = general;
        RecalculateDerivedStats();
        CurrentHP = Mathf.Clamp(Mathf.RoundToInt(MaxHP * healthRatio), 1, MaxHP);

        if (generalMarker != null)
        {
            generalMarker.SetActive(AssignedGeneral != null);
        }

        RefreshStatusVisuals();
    }

    public string GetDisplayName()
    {
        return Tile.GetFactionName(Faction) + " " + Tile.GetUnitTypeName(UnitType);
    }

    public Tile GetCurrentTile()
    {
        return gridManager != null ? gridManager.GetTile(GridPosition) : null;
    }

    private void ApplyStats(UnitType unitType)
    {
        switch (unitType)
        {
            case UnitType.Tank:
                BaseMaxHP = 180;
                BaseAttack = 60;
                MoveRange = 5;
                AttackRange = 1;
                break;
            case UnitType.Artillery:
                BaseMaxHP = 90;
                BaseAttack = 50;
                MoveRange = 2;
                AttackRange = 3;
                break;
            case UnitType.Motorized:
                BaseMaxHP = 120;
                BaseAttack = 40;
                MoveRange = 5;
                AttackRange = 1;
                break;
            case UnitType.Recon:
                BaseMaxHP = 80;
                BaseAttack = 20;
                MoveRange = 6;
                AttackRange = 1;
                break;
            case UnitType.AntiTank:
                BaseMaxHP = 100;
                BaseAttack = 60;
                MoveRange = 2;
                AttackRange = 1;
                break;
            case UnitType.Cavalry:
                BaseMaxHP = 90;
                BaseAttack = 30;
                MoveRange = 4;
                AttackRange = 1;
                break;
            default:
                BaseMaxHP = 100;
                BaseAttack = 30;
                MoveRange = 3;
                AttackRange = 1;
                break;
        }

        RecalculateDerivedStats();
    }

    private void CreateVisuals()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = PrototypeSprites.Circle;
        spriteRenderer.color = GetBaseColor();
        spriteRenderer.sortingOrder = 10;
        transform.localScale = Vector3.one;

        CreateBadgeInset();
        CreateSelectionRing();
        CreateUnitModel();
        CreateGeneralMarker();
        CreateGeneralPortraitOverlay();
        CreateFactionIcon();
        CreateHealthBar();

        GameObject labelObject = new GameObject("Unit Type Label");
        labelObject.transform.SetParent(transform);
        labelObject.transform.localPosition = new Vector3(0.14f, -0.64f, -0.08f);
        labelObject.transform.localScale = Vector3.one;

        statusLabel = labelObject.AddComponent<TextMesh>();
        statusLabel.font = PrototypeFonts.Chinese;
        statusLabel.anchor = TextAnchor.MiddleCenter;
        statusLabel.alignment = TextAlignment.Center;
        statusLabel.characterSize = 0.052f;
        statusLabel.fontSize = 52;
        statusLabel.color = Color.white;

        MeshRenderer labelRenderer = labelObject.GetComponent<MeshRenderer>();
        if (statusLabel.font != null)
        {
            labelRenderer.sharedMaterial = statusLabel.font.material;
        }
        labelRenderer.sortingOrder = 20;
    }

    private void CreateBadgeInset()
    {
        GameObject insetObject = new GameObject("Faction Badge Inset");
        insetObject.transform.SetParent(transform);
        insetObject.transform.localPosition = new Vector3(0f, 0f, -0.025f);
        insetObject.transform.localScale = new Vector3(0.82f, 0.82f, 1f);

        SpriteRenderer insetRenderer = insetObject.AddComponent<SpriteRenderer>();
        insetRenderer.sprite = PrototypeSprites.Circle;
        insetRenderer.color = Faction == Faction.German
            ? new Color(0.22f, 0.25f, 0.27f, 0.98f)
            : new Color(0.31f, 0.22f, 0.16f, 0.98f);
        insetRenderer.sortingOrder = 11;
    }

    private void CreateSelectionRing()
    {
        selectionRing = new GameObject("Selection Ring");
        selectionRing.transform.SetParent(transform);
        selectionRing.transform.localPosition = new Vector3(0f, 0f, -0.04f);
        selectionRing.transform.localScale = new Vector3(1.08f, 1.08f, 1f);

        SpriteRenderer ringRenderer = selectionRing.AddComponent<SpriteRenderer>();
        ringRenderer.sprite = PrototypeSprites.Circle;
        ringRenderer.color = new Color(0.94f, 0.69f, 0.18f, 0.72f);
        ringRenderer.sortingOrder = 12;
        selectionRing.SetActive(false);
    }

    private void CreateGeneralMarker()
    {
        generalMarker = new GameObject("General Marker");
        generalMarker.transform.SetParent(transform);
        generalMarker.transform.localPosition = new Vector3(-0.35f, 0.32f, -0.07f);
        generalMarker.transform.localScale = new Vector3(0.16f, 0.16f, 1f);
        generalMarker.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);

        SpriteRenderer markerRenderer = generalMarker.AddComponent<SpriteRenderer>();
        markerRenderer.sprite = PrototypeSprites.Square;
        markerRenderer.color = new Color(0.86f, 0.62f, 0.16f);
        markerRenderer.sortingOrder = 19;
        generalMarker.SetActive(false);
    }

    private void CreateFactionIcon()
    {
        GameObject iconObject = new GameObject("Faction Icon");
        iconObject.transform.SetParent(transform);
        iconObject.transform.localPosition = new Vector3(-0.32f, -0.52f, -0.08f);
        iconObject.transform.localScale = new Vector3(0.54f, 0.54f, 1f);

        factionIconRenderer = iconObject.AddComponent<SpriteRenderer>();
        factionIconRenderer.sprite = LoadResourceSprite(Faction == Faction.German ? "UI/german_cross" : "UI/poland_shield");
        factionIconRenderer.color = Color.white;
        factionIconRenderer.sortingOrder = 23;
    }

    private void CreateHealthBar()
    {
        GameObject backObject = new GameObject("Health Bar Back");
        backObject.transform.SetParent(transform);
        backObject.transform.localPosition = new Vector3(0.09f, -0.52f, -0.075f);
        backObject.transform.localScale = new Vector3(HealthBarWidth + 0.04f, 0.105f, 1f);

        healthBarBackRenderer = backObject.AddComponent<SpriteRenderer>();
        healthBarBackRenderer.sprite = PrototypeSprites.Square;
        healthBarBackRenderer.color = new Color(0.025f, 0.028f, 0.03f, 0.92f);
        healthBarBackRenderer.sortingOrder = 21;

        GameObject fillObject = new GameObject("Health Bar Fill");
        fillObject.transform.SetParent(transform);
        fillObject.transform.localScale = new Vector3(HealthBarWidth, 0.062f, 1f);

        healthBarFillRenderer = fillObject.AddComponent<SpriteRenderer>();
        healthBarFillRenderer.sprite = PrototypeSprites.Square;
        healthBarFillRenderer.color = Color.green;
        healthBarFillRenderer.sortingOrder = 22;
    }

    private void CreateGeneralPortraitOverlay()
    {
        GameObject portraitObject = new GameObject("Assigned General Portrait Overlay");
        portraitObject.transform.SetParent(transform);
        portraitObject.transform.localPosition = new Vector3(0f, 0.68f, -0.07f);
        portraitObject.transform.localScale = new Vector3(0.32f, 0.32f, 1f);

        generalPortraitRenderer = portraitObject.AddComponent<SpriteRenderer>();
        generalPortraitRenderer.color = new Color(1f, 1f, 1f, 0.48f);
        generalPortraitRenderer.sortingOrder = 18;
        portraitObject.SetActive(false);
    }

    private void CreateUnitModel()
    {
        Sprite generatedSprite = LoadGeneratedSprite();
        if (generatedSprite != null)
        {
            GameObject modelObject = new GameObject("AI Generated Unit Model");
            modelObject.transform.SetParent(transform);
            modelObject.transform.localPosition = new Vector3(0f, 0f, -0.04f);
            modelObject.transform.localScale = new Vector3(0.72f, 0.72f, 1f);

            SpriteRenderer modelRenderer = modelObject.AddComponent<SpriteRenderer>();
            modelRenderer.sprite = generatedSprite;
            modelRenderer.color = Color.white;
            modelRenderer.sortingOrder = 15;
            return;
        }

        Color mainColor = GetMainColor();
        Color detailColor = GetDetailColor();
        Color darkColor = GetDarkColor();

        if (UnitType == UnitType.Tank)
        {
            CreatePart("Tank Hull", PrototypeSprites.Square, new Vector3(0f, -0.03f, 0f), new Vector3(0.68f, 0.32f, 1f), mainColor, 13);
            CreatePart("Tank Turret", PrototypeSprites.Square, new Vector3(-0.05f, 0.11f, 0f), new Vector3(0.34f, 0.24f, 1f), detailColor, 14);
            CreatePart("Tank Barrel", PrototypeSprites.Square, new Vector3(0.29f, 0.12f, 0f), new Vector3(0.34f, 0.07f, 1f), detailColor, 14);
            CreatePart("Left Track", PrototypeSprites.Square, new Vector3(0f, -0.23f, 0f), new Vector3(0.72f, 0.09f, 1f), darkColor, 12);
            CreatePart("Right Track", PrototypeSprites.Square, new Vector3(0f, 0.20f, 0f), new Vector3(0.72f, 0.09f, 1f), darkColor, 12);
        }
        else if (UnitType == UnitType.Motorized)
        {
            CreatePart("Truck Bed", PrototypeSprites.Square, new Vector3(-0.08f, 0f, 0f), new Vector3(0.52f, 0.30f, 1f), mainColor, 13);
            CreatePart("Truck Cab", PrototypeSprites.Square, new Vector3(0.28f, 0.02f, 0f), new Vector3(0.22f, 0.28f, 1f), detailColor, 14);
            CreatePart("Wheel A", PrototypeSprites.Circle, new Vector3(-0.28f, -0.2f, 0f), new Vector3(0.16f, 0.16f, 1f), darkColor, 15);
            CreatePart("Wheel B", PrototypeSprites.Circle, new Vector3(0.22f, -0.2f, 0f), new Vector3(0.16f, 0.16f, 1f), darkColor, 15);
        }
        else if (UnitType == UnitType.Recon)
        {
            CreatePart("Recon Hull", PrototypeSprites.Square, new Vector3(0f, -0.02f, 0f), new Vector3(0.54f, 0.28f, 1f), mainColor, 13);
            CreatePart("Recon Nose", PrototypeSprites.Square, new Vector3(0.28f, 0f, 0f), new Vector3(0.18f, 0.18f, 1f), detailColor, 14);
            CreatePart("Recon Mark", PrototypeSprites.Circle, new Vector3(-0.12f, 0.11f, 0f), new Vector3(0.12f, 0.12f, 1f), detailColor, 15);
            CreatePart("Wheel A", PrototypeSprites.Circle, new Vector3(-0.24f, -0.2f, 0f), new Vector3(0.14f, 0.14f, 1f), darkColor, 15);
            CreatePart("Wheel B", PrototypeSprites.Circle, new Vector3(0.24f, -0.2f, 0f), new Vector3(0.14f, 0.14f, 1f), darkColor, 15);
        }
        else if (UnitType == UnitType.Artillery)
        {
            CreatePart("Gun Shield", PrototypeSprites.Square, new Vector3(-0.08f, 0f, 0f), new Vector3(0.26f, 0.34f, 1f), mainColor, 13);
            CreatePart("Gun Barrel", PrototypeSprites.Square, new Vector3(0.23f, 0.11f, 0f), new Vector3(0.48f, 0.08f, 1f), detailColor, 14);
            CreatePart("Left Wheel", PrototypeSprites.Circle, new Vector3(-0.22f, -0.23f, 0f), new Vector3(0.22f, 0.22f, 1f), darkColor, 14);
            CreatePart("Right Wheel", PrototypeSprites.Circle, new Vector3(0.12f, -0.23f, 0f), new Vector3(0.22f, 0.22f, 1f), darkColor, 14);
        }
        else if (UnitType == UnitType.AntiTank)
        {
            CreatePart("AT Shield", PrototypeSprites.Square, new Vector3(-0.12f, 0.02f, 0f), new Vector3(0.22f, 0.30f, 1f), mainColor, 13);
            CreatePart("AT Barrel", PrototypeSprites.Square, new Vector3(0.25f, 0.07f, 0f), new Vector3(0.56f, 0.06f, 1f), detailColor, 14);
            CreatePart("AT Wheel A", PrototypeSprites.Circle, new Vector3(-0.18f, -0.22f, 0f), new Vector3(0.18f, 0.18f, 1f), darkColor, 15);
            CreatePart("AT Wheel B", PrototypeSprites.Circle, new Vector3(0.05f, -0.22f, 0f), new Vector3(0.18f, 0.18f, 1f), darkColor, 15);
        }
        else if (UnitType == UnitType.Cavalry)
        {
            CreatePart("Horse Body", PrototypeSprites.Square, new Vector3(0f, -0.08f, 0f), new Vector3(0.52f, 0.20f, 1f), mainColor, 13);
            CreatePart("Horse Head", PrototypeSprites.Circle, new Vector3(0.32f, 0.05f, 0f), new Vector3(0.18f, 0.18f, 1f), mainColor, 14);
            CreatePart("Rider", PrototypeSprites.Circle, new Vector3(-0.05f, 0.19f, 0f), new Vector3(0.18f, 0.18f, 1f), detailColor, 15);
            CreatePart("Leg A", PrototypeSprites.Square, new Vector3(-0.18f, -0.25f, 0f), new Vector3(0.06f, 0.18f, 1f), darkColor, 14);
            CreatePart("Leg B", PrototypeSprites.Square, new Vector3(0.18f, -0.25f, 0f), new Vector3(0.06f, 0.18f, 1f), darkColor, 14);
        }
        else
        {
            CreatePart("Infantry Body", PrototypeSprites.Square, new Vector3(0f, -0.09f, 0f), new Vector3(0.28f, 0.42f, 1f), mainColor, 13);
            CreatePart("Infantry Head", PrototypeSprites.Circle, new Vector3(0f, 0.22f, 0f), new Vector3(0.24f, 0.24f, 1f), detailColor, 14);
            CreatePart("Infantry Rifle", PrototypeSprites.Square, new Vector3(0.23f, -0.02f, 0f), new Vector3(0.38f, 0.06f, 1f), darkColor, 15);
            CreatePart("Infantry Pack", PrototypeSprites.Square, new Vector3(-0.20f, -0.08f, 0f), new Vector3(0.12f, 0.24f, 1f), darkColor, 12);
        }
    }

    private void CreatePart(string partName, Sprite sprite, Vector3 localPosition, Vector3 localScale, Color color, int sortingOrder)
    {
        GameObject partObject = new GameObject(partName);
        partObject.transform.SetParent(transform);
        partObject.transform.localPosition = localPosition;
        partObject.transform.localScale = localScale;

        SpriteRenderer partRenderer = partObject.AddComponent<SpriteRenderer>();
        partRenderer.sprite = sprite;
        partRenderer.color = color;
        partRenderer.sortingOrder = sortingOrder;
    }

    private Color GetBaseColor()
    {
        if (Faction == Faction.German)
        {
            return new Color(0.10f, 0.12f, 0.13f, 0.98f);
        }

        return new Color(0.56f, 0.08f, 0.10f, 0.98f);
    }

    private Color GetMainColor()
    {
        if (Faction == Faction.German)
        {
            return new Color(0.28f, 0.31f, 0.32f);
        }

        return new Color(0.38f, 0.39f, 0.21f);
    }

    private Color GetDetailColor()
    {
        if (Faction == Faction.German)
        {
            return new Color(0.48f, 0.52f, 0.52f);
        }

        return new Color(0.82f, 0.78f, 0.63f);
    }

    private Color GetDarkColor()
    {
        if (Faction == Faction.German)
        {
            return new Color(0.12f, 0.13f, 0.13f);
        }

        return new Color(0.27f, 0.17f, 0.12f);
    }

    private void RefreshStatusVisuals()
    {
        if (statusLabel != null)
        {
            statusLabel.text = GetShortCode();
        }

        float healthRatio = MaxHP > 0 ? Mathf.Clamp01(CurrentHP / (float)MaxHP) : 0f;
        if (healthBarFillRenderer != null)
        {
            float fillWidth = HealthBarWidth * healthRatio;
            Transform fillTransform = healthBarFillRenderer.transform;
            fillTransform.localScale = new Vector3(fillWidth, 0.062f, 1f);
            fillTransform.localPosition = new Vector3(0.09f - HealthBarWidth * 0.5f + fillWidth * 0.5f, -0.52f, -0.085f);
            healthBarFillRenderer.color = GetHealthColor(healthRatio);
        }

        if (generalPortraitRenderer != null)
        {
            if (AssignedGeneral != null)
            {
                generalPortraitRenderer.sprite = LoadResourceSprite(AssignedGeneral.PortraitResource);
                generalPortraitRenderer.gameObject.SetActive(generalPortraitRenderer.sprite != null);
            }
            else
            {
                generalPortraitRenderer.gameObject.SetActive(false);
            }
        }
    }

    private void RecalculateDerivedStats()
    {
        MaxHP = BaseMaxHP + (AssignedGeneral != null ? AssignedGeneral.HPBonus : 0);
        Attack = BaseAttack + (AssignedGeneral != null ? AssignedGeneral.AttackBonus : 0);
    }

    private Color GetHealthColor(float healthRatio)
    {
        Color red = new Color(0.86f, 0.08f, 0.05f, 0.95f);
        Color yellow = new Color(0.95f, 0.72f, 0.12f, 0.95f);
        Color green = new Color(0.20f, 0.82f, 0.24f, 0.95f);

        if (healthRatio < 0.5f)
        {
            return Color.Lerp(red, yellow, healthRatio * 2f);
        }

        return Color.Lerp(yellow, green, (healthRatio - 0.5f) * 2f);
    }

    private Sprite LoadResourceSprite(string resourcePath)
    {
        if (string.IsNullOrEmpty(resourcePath))
        {
            return null;
        }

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

    private Sprite LoadGeneratedSprite()
    {
        string resourceName = GetSpriteResourceName();
        string resourcePath = Faction == Faction.Poland
            ? "UnitSprites/Poland/" + resourceName
            : "UnitSprites/" + resourceName;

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

    private string GetSpriteResourceName()
    {
        switch (UnitType)
        {
            case UnitType.Tank:
                return "tank";
            case UnitType.Artillery:
                return "artillery";
            case UnitType.Motorized:
                return "motorized";
            case UnitType.Recon:
                return "recon";
            case UnitType.AntiTank:
                return "antitank";
            case UnitType.Cavalry:
                return "cavalry";
            default:
                return "infantry";
        }
    }

    private string GetShortCode()
    {
        switch (UnitType)
        {
            case UnitType.Tank:
                return "坦";
            case UnitType.Artillery:
                return "炮";
            case UnitType.Motorized:
                return "摩";
            case UnitType.Recon:
                return "侦";
            case UnitType.AntiTank:
                return "反";
            case UnitType.Cavalry:
                return "骑";
            default:
                return "步";
        }
    }
}
