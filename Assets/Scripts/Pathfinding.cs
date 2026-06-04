using System.Collections.Generic;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{
    private GridManager gridManager;
    private UnitManager unitManager;

    public void Initialize(GridManager grid, UnitManager units)
    {
        gridManager = grid;
        unitManager = units;
    }

    public List<Tile> GetReachableTiles(Unit unit)
    {
        List<Tile> reachableTiles = new List<Tile>();
        if (unit == null || !unit.IsAlive)
        {
            return reachableTiles;
        }

        // This is a small Dijkstra-style search with terrain costs.
        Dictionary<Vector2Int, int> moveCosts = new Dictionary<Vector2Int, int>();
        Queue<Vector2Int> frontier = new Queue<Vector2Int>();

        moveCosts[unit.GridPosition] = 0;
        frontier.Enqueue(unit.GridPosition);

        while (frontier.Count > 0)
        {
            Vector2Int currentPosition = frontier.Dequeue();
            List<Tile> neighbors = gridManager.GetNeighbors(currentPosition);

            for (int i = 0; i < neighbors.Count; i++)
            {
                Tile neighbor = neighbors[i];
                if (neighbor == null)
                {
                    continue;
                }

                if (!neighbor.IsPassable())
                {
                    continue;
                }

                if (unitManager.IsTileOccupied(neighbor.GridPosition, unit))
                {
                    continue;
                }

                int newCost = moveCosts[currentPosition] + neighbor.GetMoveCost();
                if (newCost > unit.MoveRange)
                {
                    continue;
                }

                bool isNewTile = !moveCosts.ContainsKey(neighbor.GridPosition);
                bool isCheaperPath = !isNewTile && newCost < moveCosts[neighbor.GridPosition];
                if (isNewTile || isCheaperPath)
                {
                    moveCosts[neighbor.GridPosition] = newCost;
                    frontier.Enqueue(neighbor.GridPosition);
                }
            }
        }

        foreach (Vector2Int position in moveCosts.Keys)
        {
            if (position == unit.GridPosition)
            {
                continue;
            }

            Tile tile = gridManager.GetTile(position);
            if (tile != null)
            {
                reachableTiles.Add(tile);
            }
        }

        return reachableTiles;
    }

    public bool CanMoveTo(Unit unit, Vector2Int targetPosition)
    {
        List<Tile> reachableTiles = GetReachableTiles(unit);
        for (int i = 0; i < reachableTiles.Count; i++)
        {
            if (reachableTiles[i].GridPosition == targetPosition)
            {
                return true;
            }
        }

        return false;
    }

    public bool IsInAttackRange(Unit attacker, Unit target)
    {
        if (attacker == null || target == null)
        {
            return false;
        }

        return GetHexDistance(attacker.GridPosition, target.GridPosition) <= attacker.AttackRange;
    }

    public List<Unit> GetEnemiesInRange(Unit unit)
    {
        List<Unit> result = new List<Unit>();
        if (unit == null)
        {
            return result;
        }

        List<Unit> enemies = unitManager.GetEnemies(unit.Faction);
        for (int i = 0; i < enemies.Count; i++)
        {
            if (IsInAttackRange(unit, enemies[i]))
            {
                result.Add(enemies[i]);
            }
        }

        return result;
    }

    public Vector2Int GetBestMoveToward(Unit unit, Vector2Int targetPosition)
    {
        Vector2Int bestPosition = unit.GridPosition;
        int bestDistance = GetHexDistance(unit.GridPosition, targetPosition);

        List<Tile> reachableTiles = GetReachableTiles(unit);
        for (int i = 0; i < reachableTiles.Count; i++)
        {
            Vector2Int candidatePosition = reachableTiles[i].GridPosition;
            int candidateDistance = GetHexDistance(candidatePosition, targetPosition);
            if (candidateDistance < bestDistance)
            {
                bestDistance = candidateDistance;
                bestPosition = candidatePosition;
            }
        }

        return bestPosition;
    }

    public List<Unit> GetEnemiesInRangeFromPosition(Unit unit, Vector2Int position)
    {
        List<Unit> result = new List<Unit>();
        if (unit == null)
        {
            return result;
        }

        List<Unit> enemies = unitManager.GetEnemies(unit.Faction);
        for (int i = 0; i < enemies.Count; i++)
        {
            if (GetHexDistance(position, enemies[i].GridPosition) <= unit.AttackRange)
            {
                result.Add(enemies[i]);
            }
        }

        return result;
    }

    public int GetHexDistance(Vector2Int a, Vector2Int b)
    {
        return gridManager.GetHexDistance(a, b);
    }
}
