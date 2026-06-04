using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public const int Width = 20;
    public const int Height = 12;

    public float TileSize = 1.15f;
    public bool ShowTerrainDebug = false;
    public Dictionary<Vector2Int, Tile> Tiles { get; private set; } = new Dictionary<Vector2Int, Tile>();

    private Transform tileParent;

    // A simplified 1939 Poland theater: coast in the north, Vistula/Bug rivers, and major campaign cities.
    public void GenerateGrid()
    {
        ClearOldGrid();
        Tiles.Clear();

        tileParent = new GameObject("Generated Grid").transform;
        tileParent.SetParent(transform);
        CreateHistoricalMapBackground();

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                Vector2Int gridPosition = new Vector2Int(x, y);
                TerrainType terrainType;
                string cityName;
                Faction owner;
                GetMapData(gridPosition, out terrainType, out cityName, out owner);

                GameObject tileObject = new GameObject("Tile_" + x + "_" + y);
                tileObject.transform.SetParent(tileParent);
                tileObject.transform.position = GridToWorld(gridPosition);

                Tile tile = tileObject.AddComponent<Tile>();
                tile.Initialize(gridPosition, terrainType, cityName, owner, PrototypeSprites.Hex, TileSize, ShowTerrainDebug);
                Tiles.Add(gridPosition, tile);
            }
        }

        PositionCamera();
    }

    public Vector3 GridToWorld(Vector2Int gridPosition)
    {
        float horizontalSpacing = TileSize * 0.866f;
        float verticalSpacing = TileSize * 0.75f;
        float rowOffset = (gridPosition.y & 1) == 1 ? horizontalSpacing * 0.5f : 0f;
        return new Vector3(gridPosition.x * horizontalSpacing + rowOffset, gridPosition.y * verticalSpacing, 0f);
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        Vector2Int nearest = new Vector2Int(-999, -999);
        float nearestDistance = float.MaxValue;
        Vector2 clickPosition = new Vector2(worldPosition.x, worldPosition.y);

        foreach (KeyValuePair<Vector2Int, Tile> pair in Tiles)
        {
            Vector3 tileWorldPosition = pair.Value.transform.position;
            float distance = Vector2.Distance(clickPosition, new Vector2(tileWorldPosition.x, tileWorldPosition.y));
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = pair.Key;
            }
        }

        return nearestDistance <= TileSize * 0.58f ? nearest : new Vector2Int(-999, -999);
    }

    public bool IsInBounds(Vector2Int gridPosition)
    {
        return gridPosition.x >= 0 && gridPosition.x < Width && gridPosition.y >= 0 && gridPosition.y < Height;
    }

    public Tile GetTile(Vector2Int gridPosition)
    {
        Tile tile;
        Tiles.TryGetValue(gridPosition, out tile);
        return tile;
    }

    public Tile GetCityByName(string cityName)
    {
        foreach (Tile tile in Tiles.Values)
        {
            if (tile.IsCity && tile.CityName == cityName)
            {
                return tile;
            }
        }

        return null;
    }

    public List<Tile> GetNeighbors(Vector2Int gridPosition)
    {
        List<Tile> neighbors = new List<Tile>();
        Vector2Int[] directions = (gridPosition.y & 1) == 0
            ? new[]
            {
                new Vector2Int(-1, 0),
                new Vector2Int(1, 0),
                new Vector2Int(-1, 1),
                new Vector2Int(0, 1),
                new Vector2Int(-1, -1),
                new Vector2Int(0, -1)
            }
            : new[]
            {
                new Vector2Int(-1, 0),
                new Vector2Int(1, 0),
                new Vector2Int(0, 1),
                new Vector2Int(1, 1),
                new Vector2Int(0, -1),
                new Vector2Int(1, -1)
            };

        for (int i = 0; i < directions.Length; i++)
        {
            Vector2Int nextPosition = gridPosition + directions[i];
            if (IsInBounds(nextPosition))
            {
                neighbors.Add(GetTile(nextPosition));
            }
        }

        return neighbors;
    }

    public int GetHexDistance(Vector2Int a, Vector2Int b)
    {
        Vector3Int cubeA = OffsetToCube(a);
        Vector3Int cubeB = OffsetToCube(b);
        return Mathf.Max(
            Mathf.Abs(cubeA.x - cubeB.x),
            Mathf.Abs(cubeA.y - cubeB.y),
            Mathf.Abs(cubeA.z - cubeB.z)
        );
    }

    public void ClearHighlights()
    {
        foreach (Tile tile in Tiles.Values)
        {
            tile.ClearHighlight();
        }
    }

    private void GetMapData(Vector2Int gridPosition, out TerrainType terrainType, out string cityName, out Faction owner)
    {
        terrainType = TerrainType.Plain;
        cityName = string.Empty;
        owner = Faction.Neutral;

        if (IsWater(gridPosition))
        {
            terrainType = TerrainType.Water;
        }
        else if (IsHill(gridPosition))
        {
            terrainType = TerrainType.Hill;
        }
        else if (IsForest(gridPosition))
        {
            terrainType = TerrainType.Forest;
        }
        else if (IsRiver(gridPosition))
        {
            terrainType = TerrainType.River;
        }

        if (IsRoad(gridPosition) && terrainType != TerrainType.Water)
        {
            terrainType = TerrainType.Road;
        }

        ApplyCityData(gridPosition, ref terrainType, ref cityName, ref owner);
    }

    private void ApplyCityData(Vector2Int gridPosition, ref TerrainType terrainType, ref string cityName, ref Faction owner)
    {
        if (gridPosition == new Vector2Int(7, 10))
        {
            SetCity("Gdansk", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(4, 6))
        {
            SetCity("Poznan", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(7, 5))
        {
            SetCity("Lodz", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(10, 6))
        {
            SetCity("Warsaw", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(8, 2))
        {
            SetCity("Krakow", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(9, 4))
        {
            SetCity("Kielce", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(9, 5))
        {
            SetCity("Radom", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(12, 4))
        {
            SetCity("Lublin", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(13, 8))
        {
            SetCity("Bialystok", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(13, 6))
        {
            SetCity("Brest", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(6, 8))
        {
            SetCity("Bydgoszcz", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(6, 7))
        {
            SetCity("Torun", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(7, 2))
        {
            SetCity("Katowice", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(9, 7))
        {
            SetCity("Modlin", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(12, 2))
        {
            SetCity("Przemysl", ref terrainType, ref cityName, ref owner);
        }
        else if (gridPosition == new Vector2Int(14, 2))
        {
            SetCity("Lwow", ref terrainType, ref cityName, ref owner);
        }
    }

    private void SetCity(string name, ref TerrainType terrainType, ref string cityName, ref Faction owner)
    {
        terrainType = TerrainType.City;
        cityName = name;
        owner = Faction.Poland;
    }

    private bool IsWater(Vector2Int p)
    {
        return (p.y == 11 && p.x >= 3 && p.x <= 9)
            || (p.y == 10 && p.x >= 4 && p.x <= 6)
            || p == new Vector2Int(8, 10);
    }

    private bool IsRoad(Vector2Int p)
    {
        return IsPoznanWarsawRoad(p)
            || IsGdanskWarsawRoad(p)
            || IsKrakowWarsawRoad(p)
            || IsWarsawBrestRoad(p)
            || IsSouthernRoad(p);
    }

    private bool IsPoznanWarsawRoad(Vector2Int p)
    {
        return p == new Vector2Int(4, 6)
            || p == new Vector2Int(5, 6)
            || p == new Vector2Int(6, 6)
            || p == new Vector2Int(7, 6)
            || p == new Vector2Int(7, 5)
            || p == new Vector2Int(8, 5)
            || p == new Vector2Int(9, 5)
            || p == new Vector2Int(10, 6);
    }

    private bool IsGdanskWarsawRoad(Vector2Int p)
    {
        return p == new Vector2Int(7, 10)
            || p == new Vector2Int(6, 9)
            || p == new Vector2Int(6, 8)
            || p == new Vector2Int(6, 7)
            || p == new Vector2Int(7, 7)
            || p == new Vector2Int(8, 7)
            || p == new Vector2Int(9, 7)
            || p == new Vector2Int(10, 6);
    }

    private bool IsKrakowWarsawRoad(Vector2Int p)
    {
        return p == new Vector2Int(8, 2)
            || p == new Vector2Int(8, 3)
            || p == new Vector2Int(9, 4)
            || p == new Vector2Int(9, 5)
            || p == new Vector2Int(10, 6);
    }

    private bool IsWarsawBrestRoad(Vector2Int p)
    {
        return p == new Vector2Int(10, 6)
            || p == new Vector2Int(11, 6)
            || p == new Vector2Int(11, 5)
            || p == new Vector2Int(12, 4)
            || p == new Vector2Int(12, 5)
            || p == new Vector2Int(13, 6);
    }

    private bool IsSouthernRoad(Vector2Int p)
    {
        return p == new Vector2Int(8, 2)
            || p == new Vector2Int(9, 2)
            || p == new Vector2Int(10, 2)
            || p == new Vector2Int(11, 2)
            || p == new Vector2Int(12, 2)
            || p == new Vector2Int(13, 2)
            || p == new Vector2Int(14, 2);
    }

    private bool IsRiver(Vector2Int p)
    {
        return IsVistulaRiver(p) || IsBugRiver(p) || IsNarewBzuraRiver(p);
    }

    private bool IsVistulaRiver(Vector2Int p)
    {
        return p == new Vector2Int(8, 2)
            || p == new Vector2Int(8, 3)
            || p == new Vector2Int(9, 4)
            || p == new Vector2Int(9, 5)
            || p == new Vector2Int(10, 6)
            || p == new Vector2Int(9, 7)
            || p == new Vector2Int(8, 7)
            || p == new Vector2Int(7, 7)
            || p == new Vector2Int(6, 7)
            || p == new Vector2Int(6, 8)
            || p == new Vector2Int(6, 9)
            || p == new Vector2Int(7, 10);
    }

    private bool IsBugRiver(Vector2Int p)
    {
        return p == new Vector2Int(13, 2)
            || p == new Vector2Int(12, 3)
            || p == new Vector2Int(12, 4)
            || p == new Vector2Int(12, 5)
            || p == new Vector2Int(13, 6)
            || p == new Vector2Int(12, 7)
            || p == new Vector2Int(13, 8)
            || p == new Vector2Int(14, 8)
            || p == new Vector2Int(15, 8)
            || p == new Vector2Int(15, 9);
    }

    private bool IsNarewBzuraRiver(Vector2Int p)
    {
        return p == new Vector2Int(7, 5)
            || p == new Vector2Int(8, 5)
            || p == new Vector2Int(9, 6)
            || p == new Vector2Int(9, 7)
            || p == new Vector2Int(10, 7)
            || p == new Vector2Int(11, 7)
            || p == new Vector2Int(12, 7)
            || p == new Vector2Int(13, 8);
    }

    private bool IsForest(Vector2Int p)
    {
        return p == new Vector2Int(4, 8)
            || p == new Vector2Int(5, 8)
            || p == new Vector2Int(6, 9)
            || p == new Vector2Int(9, 9)
            || p == new Vector2Int(10, 9)
            || p == new Vector2Int(11, 9)
            || p == new Vector2Int(12, 7)
            || p == new Vector2Int(13, 7)
            || p == new Vector2Int(14, 6)
            || p == new Vector2Int(15, 6)
            || p == new Vector2Int(16, 6)
            || p == new Vector2Int(6, 4)
            || p == new Vector2Int(7, 4)
            || p == new Vector2Int(11, 2)
            || p == new Vector2Int(13, 2);
    }

    private bool IsHill(Vector2Int p)
    {
        return (p.y == 0 && p.x >= 5 && p.x <= 16)
            || (p.y == 1 && p.x >= 6 && p.x <= 15)
            || (p.y == 2 && p.x >= 7 && p.x <= 14);
    }

    private void CreateHistoricalMapBackground()
    {
        Sprite mapSprite = LoadResourceSprite("Maps/poland_1939_battlefield_v2");
        if (mapSprite == null)
        {
            mapSprite = LoadResourceSprite("Maps/poland_1939_battlefield");
        }

        if (mapSprite == null)
        {
            Debug.LogWarning("Historical map background was not found. Logical terrain will still work.");
            return;
        }

        Vector3 bottomLeftCenter = GridToWorld(Vector2Int.zero);
        Vector3 topRightCenter = GridToWorld(new Vector2Int(Width - 1, Height - 1));
        float halfWidth = TileSize * 0.433f;
        float halfHeight = TileSize * 0.5f;

        float left = bottomLeftCenter.x - halfWidth;
        float right = topRightCenter.x + halfWidth;
        float bottom = bottomLeftCenter.y - halfHeight;
        float top = topRightCenter.y + halfHeight;

        GameObject backgroundObject = new GameObject("Historical 1939 Battlefield Map");
        backgroundObject.transform.SetParent(tileParent);
        backgroundObject.transform.position = new Vector3((left + right) * 0.5f, (bottom + top) * 0.5f, 0.25f);

        SpriteRenderer renderer = backgroundObject.AddComponent<SpriteRenderer>();
        renderer.sprite = mapSprite;
        renderer.color = Color.white;
        renderer.sortingOrder = -50;

        float worldWidth = right - left;
        float worldHeight = top - bottom;
        backgroundObject.transform.localScale = new Vector3(
            worldWidth / mapSprite.bounds.size.x,
            worldHeight / mapSprite.bounds.size.y,
            1f
        );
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

    private void PositionCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            mainCamera = cameraObject.AddComponent<Camera>();
        }

        mainCamera.orthographic = true;
        Vector3 bottomLeft = GridToWorld(Vector2Int.zero);
        Vector3 topRight = GridToWorld(new Vector2Int(Width - 1, Height - 1));
        mainCamera.transform.position = new Vector3((bottomLeft.x + topRight.x) * 0.5f, (bottomLeft.y + topRight.y) * 0.5f, -10f);
        mainCamera.orthographicSize = 6.2f;
        mainCamera.backgroundColor = new Color(0.07f, 0.09f, 0.1f);
    }

    private Vector3Int OffsetToCube(Vector2Int offset)
    {
        int x = offset.x - (offset.y - (offset.y & 1)) / 2;
        int z = offset.y;
        int y = -x - z;
        return new Vector3Int(x, y, z);
    }

    private void ClearOldGrid()
    {
        Transform oldGrid = transform.Find("Generated Grid");
        if (oldGrid == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Destroy(oldGrid.gameObject);
        }
        else
        {
            DestroyImmediate(oldGrid.gameObject);
        }
    }
}
