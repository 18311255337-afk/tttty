using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    private GridManager gridManager;
    private UnitManager unitManager;
    private Pathfinding pathfinding;
    private GameManager gameManager;

    public void Initialize(GridManager grid, UnitManager units, Pathfinding path, GameManager game)
    {
        gridManager = grid;
        unitManager = units;
        pathfinding = path;
        gameManager = game;
    }

    public bool Attack(Unit attacker, Unit defender)
    {
        // Combat is intentionally fixed-damage for the first playable prototype.
        if (attacker == null || defender == null)
        {
            return false;
        }

        if (!attacker.IsAlive || !defender.IsAlive)
        {
            return false;
        }

        if (attacker.Faction == defender.Faction || attacker.HasAttacked)
        {
            return false;
        }

        if (!pathfinding.IsInAttackRange(attacker, defender))
        {
            return false;
        }

        defender.TakeDamage(CalculateDamage(attacker, defender));
        attacker.HasAttacked = true;

        if (!defender.IsAlive)
        {
            unitManager.RemoveUnit(defender);
        }

        gameManager.AfterCombatResolved();
        return true;
    }

    public int CalculateDamage(Unit attacker, Unit defender)
    {
        if (attacker == null || defender == null)
        {
            return 0;
        }

        float multiplier = 1f;

        // Mild matchup bonuses keep roles distinct without making any unit type dominant.
        if (attacker.UnitType == UnitType.AntiTank && (defender.UnitType == UnitType.Tank || defender.UnitType == UnitType.Recon))
        {
            multiplier += 0.2f;
        }
        else if (attacker.UnitType == UnitType.Tank && defender.UnitType == UnitType.Infantry)
        {
            multiplier += 0.1f;
        }
        else if (attacker.UnitType == UnitType.Artillery && defender.UnitType == UnitType.AntiTank)
        {
            multiplier += 0.1f;
        }

        Tile defenderTile = gridManager != null ? gridManager.GetTile(defender.GridPosition) : null;
        if (defenderTile != null)
        {
            if (defenderTile.TerrainType == TerrainType.City)
            {
                multiplier -= 0.12f;
            }
            else if (defenderTile.TerrainType == TerrainType.Forest || defenderTile.TerrainType == TerrainType.Hill)
            {
                multiplier -= 0.08f;
            }
        }

        multiplier = Mathf.Clamp(multiplier, 0.75f, 1.25f);
        return Mathf.Max(10, Mathf.RoundToInt(attacker.Attack * multiplier));
    }
}
