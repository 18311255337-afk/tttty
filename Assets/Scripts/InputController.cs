using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputController : MonoBehaviour
{
    public Unit SelectedUnit { get; private set; }

    private GridManager gridManager;
    private UnitManager unitManager;
    private Pathfinding pathfinding;
    private CombatSystem combatSystem;
    private GameManager gameManager;
    private bool inputEnabled;
    private bool touchTracking;
    private float touchStartTime;
    private Vector2 touchStartPosition;

    private readonly List<Tile> highlightedTiles = new List<Tile>();

    // Mouse input is used first; touch input is also accepted for early Android testing.
    public void Initialize(GridManager grid, UnitManager units, Pathfinding path, CombatSystem combat, GameManager game)
    {
        gridManager = grid;
        unitManager = units;
        pathfinding = path;
        combatSystem = combat;
        gameManager = game;
        inputEnabled = true;
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
    }

    private void Update()
    {
        if (!inputEnabled || gameManager == null || gameManager.CurrentTurn != TurnState.PlayerTurn)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            gameManager.CloseGeneralDeployment();
            HandleScreenClick(Input.mousePosition);
        }

        if (Input.GetMouseButtonDown(1))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            HandleRightClick(Input.mousePosition);
        }

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                {
                    touchTracking = false;
                    return;
                }

                touchTracking = true;
                touchStartTime = Time.unscaledTime;
                touchStartPosition = touch.position;
            }
            else if (touch.phase == TouchPhase.Moved && Vector2.Distance(touch.position, touchStartPosition) > 30f)
            {
                touchTracking = false;
            }
            else if (touchTracking && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
            {
                float heldTime = Time.unscaledTime - touchStartTime;
                touchTracking = false;

                if (heldTime >= 0.55f)
                {
                    HandleRightClick(touch.position);
                }
                else
                {
                    gameManager.CloseGeneralDeployment();
                    HandleScreenClick(touch.position);
                }
            }
        }
    }

    public void ClearSelection()
    {
        if (SelectedUnit != null)
        {
            SelectedUnit.SetSelected(false);
        }

        SelectedUnit = null;
        ClearHighlights();

        if (gameManager != null)
        {
            gameManager.CloseGeneralDeployment();
            gameManager.RefreshSelectedUnitUI(null);
        }
    }

    private void HandleScreenClick(Vector2 screenPosition)
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return;
        }

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -mainCamera.transform.position.z));
        Vector2Int gridPosition = gridManager.WorldToGrid(worldPosition);

        if (!gridManager.IsInBounds(gridPosition))
        {
            return;
        }

        Unit clickedUnit = unitManager.GetUnitAt(gridPosition);

        if (SelectedUnit != null && clickedUnit != null && clickedUnit.Faction != SelectedUnit.Faction)
        {
            TryAttackSelectedUnit(clickedUnit);
            return;
        }

        if (clickedUnit != null && clickedUnit.Faction == Faction.German)
        {
            SelectUnit(clickedUnit);
            return;
        }

        if (SelectedUnit != null && clickedUnit == null)
        {
            TryMoveSelectedUnit(gridPosition);
        }
    }

    private void HandleRightClick(Vector2 screenPosition)
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return;
        }

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -mainCamera.transform.position.z));
        Vector2Int gridPosition = gridManager.WorldToGrid(worldPosition);
        if (!gridManager.IsInBounds(gridPosition))
        {
            return;
        }

        Unit clickedUnit = unitManager.GetUnitAt(gridPosition);
        if (clickedUnit == null || clickedUnit.Faction != Faction.German)
        {
            return;
        }

        SelectUnit(clickedUnit);
        gameManager.OpenGeneralDeployment(clickedUnit);
    }

    private void SelectUnit(Unit unit)
    {
        if (SelectedUnit != null)
        {
            SelectedUnit.SetSelected(false);
        }

        SelectedUnit = unit;
        SelectedUnit.SetSelected(true);
        RefreshHighlights();
        gameManager.RefreshSelectedUnitUI(SelectedUnit);
    }

    private void TryMoveSelectedUnit(Vector2Int targetPosition)
    {
        if (SelectedUnit == null || SelectedUnit.HasMoved)
        {
            return;
        }

        if (!pathfinding.CanMoveTo(SelectedUnit, targetPosition))
        {
            return;
        }

        SelectedUnit.SetGridPosition(targetPosition);
        SelectedUnit.HasMoved = true;

        gameManager.HandleUnitMoved(SelectedUnit);
        RefreshHighlights();
        gameManager.RefreshSelectedUnitUI(SelectedUnit);
    }

    private void TryAttackSelectedUnit(Unit target)
    {
        if (SelectedUnit == null || SelectedUnit.HasAttacked)
        {
            return;
        }

        bool attackHappened = combatSystem.Attack(SelectedUnit, target);
        if (attackHappened)
        {
            RefreshHighlights();
            gameManager.RefreshSelectedUnitUI(SelectedUnit);
        }
    }

    private void RefreshHighlights()
    {
        ClearHighlights();

        if (SelectedUnit == null)
        {
            return;
        }

        // Yellow means movement. Red means an enemy can be attacked now.
        if (!SelectedUnit.HasMoved)
        {
            List<Tile> reachableTiles = pathfinding.GetReachableTiles(SelectedUnit);
            for (int i = 0; i < reachableTiles.Count; i++)
            {
                Tile tile = reachableTiles[i];
                tile.SetHighlight(true, new Color(1f, 0.9f, 0.05f, 0.38f));
                highlightedTiles.Add(tile);
            }
        }

        if (!SelectedUnit.HasAttacked)
        {
            List<Unit> enemiesInRange = pathfinding.GetEnemiesInRange(SelectedUnit);
            for (int i = 0; i < enemiesInRange.Count; i++)
            {
                Tile enemyTile = gridManager.GetTile(enemiesInRange[i].GridPosition);
                if (enemyTile != null)
                {
                    enemyTile.SetHighlight(true, new Color(1f, 0.05f, 0.05f, 0.45f));
                    highlightedTiles.Add(enemyTile);
                }
            }
        }
    }

    private void ClearHighlights()
    {
        for (int i = 0; i < highlightedTiles.Count; i++)
        {
            if (highlightedTiles[i] != null)
            {
                highlightedTiles[i].ClearHighlight();
            }
        }

        highlightedTiles.Clear();
    }
}
