using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int CurrentRound { get; private set; } = 1;
    public int MaxRounds = 20;
    public TurnState CurrentTurn { get; private set; } = TurnState.PlayerTurn;

    private GridManager gridManager;
    private UnitManager unitManager;
    private InputController inputController;
    private CombatSystem combatSystem;
    private AIController aiController;
    private UIManager uiManager;
    private Pathfinding pathfinding;
    private GeneralManager generalManager;

    // GameManager owns the high-level flow: setup, turns, city capture, and game over.
    private void Awake()
    {
        Instance = this;
        CacheReferences();
    }

    private void Start()
    {
        StartNewGame();
    }

    public void StartNewGame()
    {
        CacheReferences();

        int suggestedRounds = Mathf.CeilToInt((GridManager.Width + GridManager.Height) * 0.62f);
        MaxRounds = Mathf.Max(MaxRounds, suggestedRounds);

        CurrentRound = 1;
        CurrentTurn = TurnState.PlayerTurn;

        gridManager.GenerateGrid();
        unitManager.Initialize(gridManager);
        generalManager.Initialize();
        pathfinding.Initialize(gridManager, unitManager);
        combatSystem.Initialize(gridManager, unitManager, pathfinding, this);
        inputController.Initialize(gridManager, unitManager, pathfinding, combatSystem, this);
        aiController.Initialize(gridManager, unitManager, pathfinding, combatSystem, this);
        uiManager.Initialize(this, generalManager);

        unitManager.SpawnInitialUnits();
        generalManager.AutoDeployPolandGenerals(unitManager);
        StartPlayerTurn();
    }

    public void EndPlayerTurn()
    {
        if (CurrentTurn != TurnState.PlayerTurn)
        {
            return;
        }

        inputController.ClearSelection();
        inputController.SetInputEnabled(false);
        StartCoroutine(EnemyTurnRoutine());
    }

    public void HandleUnitMoved(Unit unit)
    {
        if (unit == null || CurrentTurn == TurnState.GameOver)
        {
            return;
        }

        Tile tile = gridManager.GetTile(unit.GridPosition);
        if (tile != null && tile.IsCity && tile.Owner != unit.Faction)
        {
            // A city changes owner as soon as a unit enters it.
            tile.SetOwner(unit.Faction);
            if (tile.CityName == "Warsaw" && unit.Faction == Faction.German)
            {
                DeclareVictory("胜利：已占领华沙！");
            }
        }

        uiManager.UpdateTurnInfo();
    }

    public void AfterCombatResolved()
    {
        if (!unitManager.HasLivingUnits(Faction.German))
        {
            DeclareDefeat("失败：作战行动未能完成！");
            return;
        }

        uiManager.UpdateTurnInfo();
    }

    public void RefreshSelectedUnitUI(Unit selectedUnit)
    {
        uiManager.UpdateSelectedUnit(selectedUnit);
    }

    public void OpenGeneralDeployment(Unit unit)
    {
        if (CurrentTurn == TurnState.PlayerTurn && unit != null && unit.Faction == Faction.German)
        {
            uiManager.ShowGeneralDeployment(unit);
        }
    }

    public void CloseGeneralDeployment()
    {
        uiManager.HideGeneralDeployment();
    }

    public void DeclareVictory(string message)
    {
        if (CurrentTurn == TurnState.GameOver)
        {
            return;
        }

        CurrentTurn = TurnState.GameOver;
        StopAllCoroutines();
        inputController.ClearSelection();
        inputController.SetInputEnabled(false);
        uiManager.UpdateTurnInfo();
        uiManager.ShowGameOver(message, true);
    }

    public void DeclareDefeat(string message)
    {
        if (CurrentTurn == TurnState.GameOver)
        {
            return;
        }

        CurrentTurn = TurnState.GameOver;
        StopAllCoroutines();
        inputController.ClearSelection();
        inputController.SetInputEnabled(false);
        uiManager.UpdateTurnInfo();
        uiManager.ShowGameOver(message, false);
    }

    private IEnumerator EnemyTurnRoutine()
    {
        CurrentTurn = TurnState.EnemyTurn;
        unitManager.ResetUnitsForFaction(Faction.Poland);
        uiManager.UpdateTurnInfo();

        yield return new WaitForSeconds(0.25f);
        yield return aiController.PlayTurn();

        if (CurrentTurn != TurnState.GameOver)
        {
            FinishEnemyTurn();
        }
    }

    private void FinishEnemyTurn()
    {
        CurrentRound++;

        if (CurrentRound > MaxRounds)
        {
            DeclareDefeat("失败：未能在限定回合内占领华沙！");
            return;
        }

        StartPlayerTurn();
    }

    private void StartPlayerTurn()
    {
        if (CurrentTurn == TurnState.GameOver)
        {
            return;
        }

        CurrentTurn = TurnState.PlayerTurn;
        unitManager.ResetUnitsForFaction(Faction.German);
        inputController.SetInputEnabled(true);
        uiManager.UpdateTurnInfo();
        uiManager.UpdateSelectedUnit(null);
    }

    private void CacheReferences()
    {
        gridManager = GetOrAddComponent<GridManager>();
        unitManager = GetOrAddComponent<UnitManager>();
        pathfinding = GetOrAddComponent<Pathfinding>();
        combatSystem = GetOrAddComponent<CombatSystem>();
        inputController = GetOrAddComponent<InputController>();
        aiController = GetOrAddComponent<AIController>();
        uiManager = GetOrAddComponent<UIManager>();
        generalManager = GetOrAddComponent<GeneralManager>();
    }

    private T GetOrAddComponent<T>() where T : Component
    {
        T component = GetComponent<T>();
        if (component == null)
        {
            component = gameObject.AddComponent<T>();
        }

        return component;
    }
}
