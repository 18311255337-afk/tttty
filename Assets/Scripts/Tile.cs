using UnityEngine;

public enum TerrainType
{
    Plain,
    Forest,
    River,
    Road,
    Hill,
    Water,
    City
}

public enum Faction
{
    Neutral,
    German,
    Poland
}

public enum UnitType
{
    Infantry,
    Tank,
    Artillery,
    Motorized,
    Recon,
    AntiTank,
    Cavalry
}

public enum TurnState
{
    PlayerTurn,
    EnemyTurn,
    GameOver
}

[RequireComponent(typeof(SpriteRenderer))]
public class Tile : MonoBehaviour
{
    public Vector2Int GridPosition { get; private set; }
    public TerrainType TerrainType { get; private set; }
    public string CityName { get; private set; }
    public Faction Owner { get; private set; }
    public bool IsCity { get { return TerrainType == TerrainType.City; } }

    private SpriteRenderer spriteRenderer;
    private GameObject highlightObject;
    private SpriteRenderer highlightRenderer;
    private TextMesh cityLabel;
    private SpriteRenderer cityLabelBackdrop;
    private bool showTerrainDebug;

    // Tiles hold movement and capture rules. The battlefield itself is one continuous image.
    public void Initialize(Vector2Int gridPosition, TerrainType terrainType, string cityName, Faction owner, Sprite hexSprite, float tileSize, bool showDebug)
    {
        GridPosition = gridPosition;
        TerrainType = terrainType;
        CityName = cityName;
        Owner = owner;
        showTerrainDebug = showDebug;

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = hexSprite;
        spriteRenderer.sortingOrder = 0;
        transform.localScale = Vector3.one * tileSize;

        CreateHighlight(hexSprite);
        CreateCityLabel();
        RefreshVisual();
    }

    public int GetMoveCost()
    {
        switch (TerrainType)
        {
            case TerrainType.Water:
                return 999;
            case TerrainType.Forest:
                return 2;
            case TerrainType.River:
                return 3;
            case TerrainType.Hill:
                return 2;
            case TerrainType.City:
                return 1;
            default:
                return 1;
        }
    }

    public bool IsPassable()
    {
        return TerrainType != TerrainType.Water;
    }

    public void SetOwner(Faction newOwner)
    {
        if (!IsCity)
        {
            return;
        }

        Owner = newOwner;
        RefreshVisual();
    }

    public void SetHighlight(bool active, Color color)
    {
        if (highlightObject == null)
        {
            return;
        }

        highlightObject.SetActive(active);
        highlightRenderer.color = color;
    }

    public void ClearHighlight()
    {
        SetHighlight(false, Color.clear);
    }

    private void CreateHighlight(Sprite squareSprite)
    {
        highlightObject = new GameObject("Highlight");
        highlightObject.transform.SetParent(transform);
        highlightObject.transform.localPosition = new Vector3(0f, 0f, -0.03f);
        highlightObject.transform.localScale = Vector3.one;

        highlightRenderer = highlightObject.AddComponent<SpriteRenderer>();
        highlightRenderer.sprite = squareSprite;
        highlightRenderer.sortingOrder = 9;
        highlightRenderer.color = new Color(1f, 0.9f, 0.1f, 0.35f);
        highlightObject.SetActive(false);
    }

    private void CreateCityLabel()
    {
        GameObject backdropObject = new GameObject("City Label Backdrop");
        backdropObject.transform.SetParent(transform);
        backdropObject.transform.localPosition = new Vector3(0f, -0.35f, -0.045f);
        backdropObject.transform.localScale = new Vector3(0.7f, 0.22f, 1f);

        cityLabelBackdrop = backdropObject.AddComponent<SpriteRenderer>();
        cityLabelBackdrop.sprite = PrototypeSprites.Square;
        cityLabelBackdrop.color = new Color(0f, 0f, 0f, 0.58f);
        cityLabelBackdrop.sortingOrder = 7;

        GameObject labelObject = new GameObject("City Label");
        labelObject.transform.SetParent(transform);
        labelObject.transform.localPosition = new Vector3(0f, -0.34f, -0.05f);
        labelObject.transform.localScale = Vector3.one;

        cityLabel = labelObject.AddComponent<TextMesh>();
        cityLabel.font = PrototypeFonts.Chinese;
        cityLabel.anchor = TextAnchor.MiddleCenter;
        cityLabel.alignment = TextAlignment.Center;
        cityLabel.characterSize = 0.065f;
        cityLabel.fontSize = 64;

        MeshRenderer labelRenderer = labelObject.GetComponent<MeshRenderer>();
        if (cityLabel.font != null)
        {
            labelRenderer.sharedMaterial = cityLabel.font.material;
        }
        labelRenderer.sortingOrder = 8;
    }

    private void RefreshVisual()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = showTerrainDebug ? GetTerrainDebugColor() : Color.clear;
        }

        if (cityLabel == null)
        {
            return;
        }

        if (IsCity)
        {
            cityLabel.text = GetCityDisplayName(CityName) + "\n" + GetFactionName(Owner);
            cityLabel.color = Color.white;
            Color ownerColor = GetFactionColor(Owner);
            ownerColor.a = 0.78f;
            cityLabelBackdrop.color = ownerColor;
            cityLabelBackdrop.gameObject.SetActive(true);
        }
        else
        {
            cityLabel.text = string.Empty;
            cityLabelBackdrop.gameObject.SetActive(false);
        }
    }

    private Color GetTerrainDebugColor()
    {
        switch (TerrainType)
        {
            case TerrainType.Forest:
                return new Color(0.16f, 0.45f, 0.19f, 0.38f);
            case TerrainType.River:
                return new Color(0.12f, 0.52f, 0.86f, 0.42f);
            case TerrainType.Road:
                return new Color(0.78f, 0.62f, 0.27f, 0.36f);
            case TerrainType.Hill:
                return new Color(0.55f, 0.45f, 0.22f, 0.38f);
            case TerrainType.Water:
                return new Color(0.08f, 0.28f, 0.62f, 0.45f);
            case TerrainType.City:
                return new Color(0.58f, 0.58f, 0.58f, 0.42f);
            default:
                return new Color(0.45f, 0.68f, 0.25f, 0.24f);
        }
    }

    public static string GetFactionName(Faction faction)
    {
        switch (faction)
        {
            case Faction.German:
                return "德军";
            case Faction.Poland:
                return "波兰军";
            default:
                return "中立";
        }
    }

    public static string GetUnitTypeName(UnitType unitType)
    {
        switch (unitType)
        {
            case UnitType.Tank:
                return "坦克";
            case UnitType.Artillery:
                return "炮兵";
            case UnitType.Motorized:
                return "摩托化步兵";
            case UnitType.Recon:
                return "侦察车";
            case UnitType.AntiTank:
                return "反坦克炮";
            case UnitType.Cavalry:
                return "骑兵";
            default:
                return "步兵";
        }
    }

    public static string GetTerrainTypeName(TerrainType terrainType)
    {
        switch (terrainType)
        {
            case TerrainType.Forest:
                return "森林";
            case TerrainType.River:
                return "河流";
            case TerrainType.Road:
                return "道路";
            case TerrainType.Hill:
                return "山地";
            case TerrainType.Water:
                return "水面";
            case TerrainType.City:
                return "城市";
            default:
                return "平原";
        }
    }

    public static string GetCityDisplayName(string cityName)
    {
        switch (cityName)
        {
            case "Gdansk":
                return "格但斯克";
            case "Poznan":
                return "波兹南";
            case "Lodz":
                return "罗兹";
            case "Warsaw":
                return "华沙";
            case "Krakow":
                return "克拉科夫";
            case "Kielce":
                return "凯尔采";
            case "Radom":
                return "拉多姆";
            case "Lublin":
                return "卢布林";
            case "Bialystok":
                return "比亚韦斯托克";
            case "Brest":
                return "布列斯特";
            case "Bydgoszcz":
                return "比得哥什";
            case "Torun":
                return "托伦";
            case "Katowice":
                return "卡托维兹";
            case "Modlin":
                return "莫德林";
            case "Przemysl":
                return "普热梅希尔";
            case "Lwow":
                return "利沃夫";
            default:
                return cityName;
        }
    }

    public static Color GetFactionColor(Faction faction)
    {
        switch (faction)
        {
            case Faction.German:
                return new Color(0.14f, 0.17f, 0.18f);
            case Faction.Poland:
                return new Color(0.56f, 0.09f, 0.11f);
            default:
                return new Color(0.72f, 0.74f, 0.70f);
        }
    }

}
