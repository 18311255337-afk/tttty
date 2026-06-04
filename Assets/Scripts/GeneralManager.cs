using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GeneralDefinition
{
    public string Id;
    public string DisplayName;
    public string Specialty;
    public int AttackBonus;
    public int HPBonus;
    public UnitType[] CompatibleTypes;
    public Unit AssignedUnit;

    public bool IsCompatible(Unit unit)
    {
        if (unit == null || unit.Faction != Faction.German)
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

    public void Initialize()
    {
        PlayerGenerals.Clear();

        PlayerGenerals.Add(new GeneralDefinition
        {
            Id = "mobile_commander",
            DisplayName = "机动战将领",
            Specialty = "坦克 / 摩托化步兵 / 侦察车",
            AttackBonus = 8,
            HPBonus = 30,
            CompatibleTypes = new[] { UnitType.Tank, UnitType.Motorized, UnitType.Recon }
        });

        PlayerGenerals.Add(new GeneralDefinition
        {
            Id = "field_commander",
            DisplayName = "野战将领",
            Specialty = "步兵 / 骑兵",
            AttackBonus = 6,
            HPBonus = 20,
            CompatibleTypes = new[] { UnitType.Infantry, UnitType.Cavalry }
        });

        PlayerGenerals.Add(new GeneralDefinition
        {
            Id = "fire_support_commander",
            DisplayName = "火力支援将领",
            Specialty = "炮兵 / 反坦克炮",
            AttackBonus = 10,
            HPBonus = 15,
            CompatibleTypes = new[] { UnitType.Artillery, UnitType.AntiTank }
        });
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
}
