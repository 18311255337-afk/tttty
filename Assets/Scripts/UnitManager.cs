using System.Collections.Generic;
using UnityEngine;

public class UnitManager : MonoBehaviour
{
    public List<Unit> Units { get; private set; } = new List<Unit>();

    private GridManager gridManager;
    private Transform unitParent;

    public void Initialize(GridManager grid)
    {
        gridManager = grid;
    }

    public void SpawnInitialUnits()
    {
        ClearUnits();

        // German player forces: west, north, and south attack groups.
        SpawnUnit(UnitType.Infantry, Faction.German, new Vector2Int(0, 5));
        SpawnUnit(UnitType.Infantry, Faction.German, new Vector2Int(0, 7));
        SpawnUnit(UnitType.Tank, Faction.German, new Vector2Int(1, 6));
        SpawnUnit(UnitType.Motorized, Faction.German, new Vector2Int(1, 8));
        SpawnUnit(UnitType.Motorized, Faction.German, new Vector2Int(2, 5));
        SpawnUnit(UnitType.Artillery, Faction.German, new Vector2Int(0, 4));
        SpawnUnit(UnitType.Recon, Faction.German, new Vector2Int(1, 9));

        SpawnUnit(UnitType.Infantry, Faction.German, new Vector2Int(9, 10));
        SpawnUnit(UnitType.Tank, Faction.German, new Vector2Int(11, 10));
        SpawnUnit(UnitType.Infantry, Faction.German, new Vector2Int(12, 10));
        SpawnUnit(UnitType.Motorized, Faction.German, new Vector2Int(13, 10));
        SpawnUnit(UnitType.Artillery, Faction.German, new Vector2Int(10, 9));
        SpawnUnit(UnitType.Recon, Faction.German, new Vector2Int(14, 9));

        SpawnUnit(UnitType.Infantry, Faction.German, new Vector2Int(6, 0));
        SpawnUnit(UnitType.Tank, Faction.German, new Vector2Int(8, 0));
        SpawnUnit(UnitType.Motorized, Faction.German, new Vector2Int(10, 0));
        SpawnUnit(UnitType.Artillery, Faction.German, new Vector2Int(12, 0));
        SpawnUnit(UnitType.Infantry, Faction.German, new Vector2Int(14, 0));

        // Polish AI defenders: city garrisons and mobile reserves.
        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(4, 6));
        SpawnUnit(UnitType.AntiTank, Faction.Poland, new Vector2Int(5, 6));
        SpawnUnit(UnitType.Cavalry, Faction.Poland, new Vector2Int(4, 7));

        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(7, 5));
        SpawnUnit(UnitType.Artillery, Faction.Poland, new Vector2Int(8, 5));
        SpawnUnit(UnitType.AntiTank, Faction.Poland, new Vector2Int(7, 6));

        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(10, 6));
        SpawnUnit(UnitType.AntiTank, Faction.Poland, new Vector2Int(9, 6));
        SpawnUnit(UnitType.Artillery, Faction.Poland, new Vector2Int(11, 6));

        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(8, 2));
        SpawnUnit(UnitType.AntiTank, Faction.Poland, new Vector2Int(9, 2));
        SpawnUnit(UnitType.Cavalry, Faction.Poland, new Vector2Int(7, 3));

        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(12, 4));
        SpawnUnit(UnitType.Artillery, Faction.Poland, new Vector2Int(12, 5));
        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(13, 8));
        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(13, 6));
        SpawnUnit(UnitType.Cavalry, Faction.Poland, new Vector2Int(7, 10));
        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(6, 8));
        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(6, 7));
        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(9, 7));
        SpawnUnit(UnitType.Infantry, Faction.Poland, new Vector2Int(12, 2));
        SpawnUnit(UnitType.Cavalry, Faction.Poland, new Vector2Int(14, 2));
    }

    public Unit SpawnUnit(UnitType unitType, Faction faction, Vector2Int gridPosition)
    {
        if (unitParent == null)
        {
            unitParent = new GameObject("Generated Units").transform;
            unitParent.SetParent(transform);
        }

        GameObject unitObject = new GameObject(faction + "_" + unitType + "_" + gridPosition.x + "_" + gridPosition.y);
        unitObject.transform.SetParent(unitParent);

        Unit unit = unitObject.AddComponent<Unit>();
        unit.Initialize(unitType, faction, gridPosition, gridManager);
        Units.Add(unit);
        return unit;
    }

    public Unit GetUnitAt(Vector2Int gridPosition)
    {
        for (int i = 0; i < Units.Count; i++)
        {
            Unit unit = Units[i];
            if (unit != null && unit.IsAlive && unit.GridPosition == gridPosition)
            {
                return unit;
            }
        }

        return null;
    }

    public bool IsTileOccupied(Vector2Int gridPosition, Unit ignoredUnit = null)
    {
        for (int i = 0; i < Units.Count; i++)
        {
            Unit unit = Units[i];
            if (unit != null && unit != ignoredUnit && unit.IsAlive && unit.GridPosition == gridPosition)
            {
                return true;
            }
        }

        return false;
    }

    public List<Unit> GetUnitsForFaction(Faction faction)
    {
        List<Unit> result = new List<Unit>();
        for (int i = 0; i < Units.Count; i++)
        {
            Unit unit = Units[i];
            if (unit != null && unit.IsAlive && unit.Faction == faction)
            {
                result.Add(unit);
            }
        }

        return result;
    }

    public List<Unit> GetEnemies(Faction faction)
    {
        List<Unit> result = new List<Unit>();
        for (int i = 0; i < Units.Count; i++)
        {
            Unit unit = Units[i];
            if (unit != null && unit.IsAlive && unit.Faction != faction)
            {
                result.Add(unit);
            }
        }

        return result;
    }

    public bool HasLivingUnits(Faction faction)
    {
        for (int i = 0; i < Units.Count; i++)
        {
            Unit unit = Units[i];
            if (unit != null && unit.IsAlive && unit.Faction == faction)
            {
                return true;
            }
        }

        return false;
    }

    public void ResetUnitsForFaction(Faction faction)
    {
        for (int i = 0; i < Units.Count; i++)
        {
            Unit unit = Units[i];
            if (unit != null && unit.IsAlive && unit.Faction == faction)
            {
                unit.ResetActions();
            }
        }
    }

    public void RemoveUnit(Unit unit)
    {
        if (unit == null)
        {
            return;
        }

        if (unit.AssignedGeneral != null)
        {
            unit.AssignedGeneral.AssignedUnit = null;
        }

        Units.Remove(unit);
        if (Application.isPlaying)
        {
            Destroy(unit.gameObject);
        }
        else
        {
            DestroyImmediate(unit.gameObject);
        }
    }

    private void ClearUnits()
    {
        for (int i = Units.Count - 1; i >= 0; i--)
        {
            RemoveUnit(Units[i]);
        }

        Units.Clear();

        Transform oldUnits = transform.Find("Generated Units");
        if (oldUnits != null)
        {
            if (Application.isPlaying)
            {
                Destroy(oldUnits.gameObject);
            }
            else
            {
                DestroyImmediate(oldUnits.gameObject);
            }
        }

        unitParent = null;
    }
}
