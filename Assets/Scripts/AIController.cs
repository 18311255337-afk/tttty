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
                score += tile.CityName == "Warsaw" ? 90f : 28f;
            }
            else if (tile.TerrainType == TerrainType.Forest || tile.TerrainType == TerrainType.Hill)
            {
                score += 12f;
            }
        }

        if (currentTile != null && currentTile.IsCity && position != unit.GridPosition)
        {
            score -= currentTile.CityName == "Warsaw" ? 70f : 18f;
        }

        Unit attackTarget = FindBestAttackTarget(unit, position);
        if (attackTarget != null)
        {
            score += 150f + ScoreAttackTarget(unit, attackTarget);
        }

        Unit nearestEnemy = FindNearestEnemy(unit, position);
        if (nearestEnemy != null)
        {
            int distance = pathfinding.GetHexDistance(position, nearestEnemy.GridPosition);
            score -= distance * 7f;
        }

        score -= CountEnemyThreats(unit, position) * 16f;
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
            score += 180f;
        }

        score += (1f - target.CurrentHP / (float)target.MaxHP) * 55f;

        if (target.AssignedGeneral != null)
        {
            score += 35f;
        }

        if (target.UnitType == UnitType.Artillery || target.UnitType == UnitType.AntiTank)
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

            int priorityA = tileA != null && tileA.IsCity ? 1 : 0;
            int priorityB = tileB != null && tileB.IsCity ? 1 : 0;
            return priorityB.CompareTo(priorityA);
        });
    }
}
