using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIController : MonoBehaviour
{
    private GridManager gridManager;
    private UnitManager unitManager;
    private Pathfinding pathfinding;
    private CombatSystem combatSystem;
    private GameManager gameManager;

    public void Initialize(GridManager grid, UnitManager units, Pathfinding path, CombatSystem combat, GameManager game)
    {
        gridManager = grid;
        unitManager = units;
        pathfinding = path;
        combatSystem = combat;
        gameManager = game;
    }

    public IEnumerator PlayTurn()
    {
        List<Unit> aiUnits = unitManager.GetUnitsForFaction(Faction.Poland);
        SortUnitsForDefense(aiUnits);

        for (int i = 0; i < aiUnits.Count; i++)
        {
            Unit unit = aiUnits[i];
            if (gameManager.CurrentTurn == TurnState.GameOver)
            {
                yield break;
            }

            if (unit == null || !unit.IsAlive)
            {
                continue;
            }

            yield return new WaitForSeconds(0.12f);

            Unit target = FindBestAttackTarget(unit, unit.GridPosition);
            if (target != null)
            {
                combatSystem.Attack(unit, target);
                yield return new WaitForSeconds(0.12f);
                continue;
            }

            Vector2Int bestMove = FindBestMove(unit);
            if (bestMove != unit.GridPosition && !unitManager.IsTileOccupied(bestMove, unit))
            {
                unit.SetGridPosition(bestMove);
                unit.HasMoved = true;
                gameManager.HandleUnitMoved(unit);
                yield return new WaitForSeconds(0.12f);
            }

            target = FindBestAttackTarget(unit, unit.GridPosition);
            if (target != null && !unit.HasAttacked)
            {
                combatSystem.Attack(unit, target);
                yield return new WaitForSeconds(0.12f);
            }
        }
    }

    private Vector2Int FindBestMove(Unit unit)
    {
        Vector2Int bestPosition = unit.GridPosition;
        float bestScore = ScorePosition(unit, unit.GridPosition);

        List<Tile> reachableTiles = pathfinding.GetReachableTiles(unit);
        for (int i = 0; i < reachableTiles.Count; i++)
        {
            Vector2Int candidate = reachableTiles[i].GridPosition;
            float score = ScorePosition(unit, candidate);
            if (score > bestScore)
            {
                bestScore = score;
                bestPosition = candidate;
            }
        }

        return bestPosition;
    }

    private float ScorePosition(Unit unit, Vector2Int position)
    {
        float score = 0f;
        Tile tile = gridManager.GetTile(position);
        Tile currentTile = gridManager.GetTile(unit.GridPosition);

        if (tile != null)
        {
            if (tile.IsCity)
            {
                score += tile.CityName == "Warsaw" ? 125f : 42f;
            }
            else if (tile.TerrainType == TerrainType.Forest || tile.TerrainType == TerrainType.Hill)
            {
                score += 16f;
            }

            if (unit.CurrentHP < unit.MaxHP * 0.42f
                && (tile.IsCity || tile.TerrainType == TerrainType.Forest || tile.TerrainType == TerrainType.Hill))
            {
                score += 28f;
            }
        }

        if (currentTile != null && currentTile.IsCity && position != unit.GridPosition)
        {
            score -= currentTile.CityName == "Warsaw" ? 120f : 34f;
        }

        Unit attackTarget = FindBestAttackTarget(unit, position);
        if (attackTarget != null)
        {
            score += 150f + ScoreAttackTarget(unit, attackTarget);

            int attackDistance = pathfinding.GetHexDistance(position, attackTarget.GridPosition);
            if (unit.UnitType == UnitType.Artillery)
            {
                score += attackDistance == unit.AttackRange ? 18f : 0f;
                score -= attackDistance <= 1 ? 28f : 0f;
            }
        }

        Unit nearestEnemy = FindNearestEnemy(unit, position);
        if (nearestEnemy != null)
        {
            int distance = pathfinding.GetHexDistance(position, nearestEnemy.GridPosition);
            score -= distance * 7f;
        }

        Unit nearestTank = FindNearestEnemyOfType(unit, position, UnitType.Tank);
        if (nearestTank != null && unit.UnitType == UnitType.AntiTank)
        {
            int tankDistance = pathfinding.GetHexDistance(position, nearestTank.GridPosition);
            score += Mathf.Max(0, 7 - tankDistance) * 12f;
        }

        int threats = CountEnemyThreats(unit, position);
        score -= threats * (unit.CurrentHP < unit.MaxHP * 0.42f ? 24f : 16f);
        return score;
    }

    private Unit FindBestAttackTarget(Unit attacker, Vector2Int fromPosition)
    {
        List<Unit> enemies = pathfinding.GetEnemiesInRangeFromPosition(attacker, fromPosition);
        Unit bestTarget = null;
        float bestScore = float.MinValue;

        for (int i = 0; i < enemies.Count; i++)
        {
            Unit enemy = enemies[i];
            float score = ScoreAttackTarget(attacker, enemy);
            if (score > bestScore)
            {
                bestScore = score;
                bestTarget = enemy;
            }
        }

        return bestTarget;
    }

    private float ScoreAttackTarget(Unit attacker, Unit target)
    {
        float score = 0f;
        if (target.CurrentHP <= combatSystem.CalculateDamage(attacker, target))
        {
            score += 210f;
        }

        score += (1f - target.CurrentHP / (float)target.MaxHP) * 75f;

        if (target.AssignedGeneral != null)
        {
            score += 55f;
        }

        if (attacker.UnitType == UnitType.AntiTank && target.UnitType == UnitType.Tank)
        {
            score += 62f;
        }
        else if (target.UnitType == UnitType.Artillery || target.UnitType == UnitType.AntiTank)
        {
            score += 22f;
        }
        else if (target.UnitType == UnitType.Tank)
        {
            score += 16f;
        }

        Tile targetTile = gridManager.GetTile(target.GridPosition);
        if (targetTile != null && targetTile.IsCity && targetTile.CityName == "Warsaw")
        {
            score += 40f;
        }

        return score;
    }

    private Unit FindNearestEnemy(Unit unit, Vector2Int fromPosition)
    {
        List<Unit> enemies = unitManager.GetEnemies(unit.Faction);
        Unit nearestEnemy = null;
        int bestDistance = int.MaxValue;

        for (int i = 0; i < enemies.Count; i++)
        {
            Unit enemy = enemies[i];
            int distance = pathfinding.GetHexDistance(fromPosition, enemy.GridPosition);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private Unit FindNearestEnemyOfType(Unit unit, Vector2Int fromPosition, UnitType unitType)
    {
        List<Unit> enemies = unitManager.GetEnemies(unit.Faction);
        Unit nearestEnemy = null;
        int bestDistance = int.MaxValue;

        for (int i = 0; i < enemies.Count; i++)
        {
            Unit enemy = enemies[i];
            if (enemy.UnitType != unitType)
            {
                continue;
            }

            int distance = pathfinding.GetHexDistance(fromPosition, enemy.GridPosition);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private int CountEnemyThreats(Unit unit, Vector2Int position)
    {
        int threats = 0;
        List<Unit> enemies = unitManager.GetEnemies(unit.Faction);
        for (int i = 0; i < enemies.Count; i++)
        {
            Unit enemy = enemies[i];
            if (pathfinding.GetHexDistance(enemy.GridPosition, position) <= enemy.AttackRange)
            {
                threats++;
            }
        }

        return threats;
    }

    private void SortUnitsForDefense(List<Unit> units)
    {
        units.Sort(delegate(Unit a, Unit b)
        {
            Tile tileA = gridManager.GetTile(a.GridPosition);
            Tile tileB = gridManager.GetTile(b.GridPosition);

            int priorityA = GetDefensePriority(a, tileA);
            int priorityB = GetDefensePriority(b, tileB);
            return priorityB.CompareTo(priorityA);
        });
    }

    private int GetDefensePriority(Unit unit, Tile tile)
    {
        int priority = 0;
        if (tile != null && tile.IsCity)
        {
            priority += tile.CityName == "Warsaw" ? 100 : 40;
        }

        if (unit.UnitType == UnitType.Artillery)
        {
            priority += 18;
        }
        else if (unit.UnitType == UnitType.AntiTank)
        {
            priority += 16;
        }

        if (unit.AssignedGeneral != null)
        {
            priority += 20;
        }

        return priority;
    }
}
