using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GeneralDefinition
{
    public string Id;
    public string DisplayName;
    public string Specialty;
    public Faction Faction;
    public string PortraitResource;
    public int AttackBonus;
    public int HPBonus;
    public UnitType[] CompatibleTypes;
    public Unit AssignedUnit;

    public bool IsCompatible(Unit unit)
    {
        if (unit == null || unit.Faction != Faction)
        {
            return false;
        }

        for (int i = 0; i < CompatibleTypes.Length; i++)
        {
            if (CompatibleTypes[i] == unit.UnitType)
            {
                return true;
            }
        }

        return false;
    }
}

public class GeneralManager : MonoBehaviour
{
    public List<GeneralDefinition> PlayerGenerals { get; private set; } = new List<GeneralDefinition>();
    public List<GeneralDefinition> PolandGenerals { get; private set; } = new List<GeneralDefinition>();

    public void Initialize()
    {
        PlayerGenerals.Clear();
        PolandGenerals.Clear();

        PlayerGenerals.Add(new GeneralDefinition
        {
            Id = "guderian",
            DisplayName = "海因茨·古德里安",
            Specialty = "装甲与机动作战",
            Faction = Faction.German,
            PortraitResource = "GeneralPortraits/guderian",
            AttackBonus = 8,
            HPBonus = 30,
            CompatibleTypes = new[] { UnitType.Tank, UnitType.Motorized, UnitType.Recon }
        });

        PlayerGenerals.Add(new GeneralDefinition
        {
            Id = "rundstedt",
            DisplayName = "格尔德·冯·伦德施泰特",
            Specialty = "集团军群推进",
            Faction = Faction.German,
            PortraitResource = "GeneralPortraits/rundstedt",
            AttackBonus = 6,
            HPBonus = 20,
            CompatibleTypes = new[] { UnitType.Infantry, UnitType.Cavalry }
        });

        PlayerGenerals.Add(new GeneralDefinition
        {
            Id = "bock",
            DisplayName = "费多尔·冯·博克",
            Specialty = "北线火力支援",
            Faction = Faction.German,
            PortraitResource = "GeneralPortraits/bock",
            AttackBonus = 10,
            HPBonus = 15,
            CompatibleTypes = new[] { UnitType.Artillery, UnitType.AntiTank, UnitType.Infantry }
        });

        PolandGenerals.Add(new GeneralDefinition
        {
            Id = "kutrzeba",
            DisplayName = "塔德乌什·库特热巴",
            Specialty = "波兹南防线与反击",
            Faction = Faction.Poland,
            PortraitResource = "GeneralPortraits/kutrzeba",
            AttackBonus = 6,
            HPBonus = 20,
            CompatibleTypes = new[] { UnitType.Infantry, UnitType.Cavalry }
        });
    }

    public void AutoDeployPolandGenerals(UnitManager unitManager)
    {
        if (unitManager == null)
        {
            return;
        }

        for (int i = 0; i < PolandGenerals.Count; i++)
        {
            GeneralDefinition general = PolandGenerals[i];
            Unit target = FindPreferredPolishUnit(unitManager, general);
            if (target != null)
            {
                DeployGeneral(general, target);
            }
        }
    }

    public bool DeployGeneral(GeneralDefinition general, Unit targetUnit)
    {
        if (general == null || targetUnit == null || !general.IsCompatible(targetUnit))
        {
            return false;
        }

        if (general.AssignedUnit != null)
        {
            general.AssignedUnit.AssignGeneral(null);
        }

        if (targetUnit.AssignedGeneral != null)
        {
            targetUnit.AssignedGeneral.AssignedUnit = null;
        }

        targetUnit.AssignGeneral(general);
        general.AssignedUnit = targetUnit;
        return true;
    }

    public bool RemoveGeneral(Unit unit)
    {
        if (unit == null || unit.AssignedGeneral == null)
        {
            return false;
        }

        GeneralDefinition general = unit.AssignedGeneral;
        unit.AssignGeneral(null);
        general.AssignedUnit = null;
        return true;
    }

    private Unit FindPreferredPolishUnit(UnitManager unitManager, GeneralDefinition general)
    {
        Vector2Int[] preferredPositions =
        {
            new Vector2Int(4, 6),
            new Vector2Int(4, 7),
            new Vector2Int(6, 8),
            new Vector2Int(7, 5)
        };

        for (int i = 0; i < preferredPositions.Length; i++)
        {
            Unit unit = unitManager.GetUnitAt(preferredPositions[i]);
            if (general.IsCompatible(unit))
            {
                return unit;
            }
        }

        List<Unit> polishUnits = unitManager.GetUnitsForFaction(Faction.Poland);
        for (int i = 0; i < polishUnits.Count; i++)
        {
            if (general.IsCompatible(polishUnits[i]))
            {
                return polishUnits[i];
            }
        }

        return null;
    }
}
