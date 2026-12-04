using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Owns the CombatState and runs the turn loop:
/// StartCombat -> player turn (block reset, energy, draw, enemies pick intents) -> EndTurn (discard hand)
/// -> enemy turn (each enemy resets block and acts) -> next player turn, until all enemies or the player are dead.
/// </summary>
public class CombatManager : MonoBehaviour
{
    public static CombatManager instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    [Header("References")]
    [SerializeField] EnemyCombat enemyPresenter;
    [SerializeField] PlayerCombat player;
    [Tooltip("Where the deck comes from")]
    [SerializeField] Inventory inventory;

    [Header("Encounter")]
    [SerializeField] CombatEncounter encounter;
    [Tooltip("The first enemy in the encounter is placed here (closest to the player), the others further away")]
    [SerializeField] Transform enemySpawnPoint;
    [SerializeField] Vector3 enemySpacing = new Vector3(2.5f, 0, 0);

    [Header("Timing")]
    [Tooltip("Pause before each enemy acts, so the player can follow what happens")]
    [SerializeField] float enemyActionDelay = 0.5f;

    [Header("Testing")]
    [Tooltip("Start the combat as soon as the scene plays, for testing the combat scene on its own")]
    [SerializeField] bool startCombatOnStart;

    [Header("Events")]
    public UnityEvent onCombatStarted;
    public UnityEvent onPlayerTurnStarted;
    public UnityEvent onCombatWon;
    public UnityEvent onCombatLost;

    /// <summary> The current combat, null when not in combat. Cards get this in Play. </summary>
    public CombatState State { get; private set; }

    public bool IsPlayerTurn => State != null && State.phase == CombatPhase.PlayerTurn;

    private void Start()
    {
        if (startCombatOnStart) StartCombat();
    }

    // combat flow
    public void StartCombat()
    {
        State = new CombatState { player = player };
        State.onCardAddedToHand += ShowCardInHand;

        player.ResetBlock();
        LoadEncounter();

        // per-combat copies, so cards can be changed during combat (cost, upgrades) without changing the deck
        foreach (CombatCard card in inventory.deck)
            State.drawPile.Add(card.Clone());
        CombatState.Shuffle(State.drawPile);

        onCombatStarted.Invoke();

        StartPlayerTurn();
    }

    void StartPlayerTurn()
    {
        State.turn++;
        State.phase = CombatPhase.PlayerTurn;

        player.ResetBlock();
        State.energy = player.energyPerTurn;

        foreach (EnemyCombat enemy in State.enemies)
            enemy.ChooseNextAction();

        State.DrawCards(player.cardsPerTurn);

        onPlayerTurnStarted.Invoke();
    }

    /// <summary> Ends the player's turn, hook this up to an End Turn button. </summary>
    public void EndTurn()
    {
        if (!IsPlayerTurn) return;

        DiscardHand();
        StartCoroutine(EnemyTurn());
    }

    IEnumerator EnemyTurn()
    {
        State.phase = CombatPhase.EnemyTurn;

        foreach (EnemyCombat enemy in new List<EnemyCombat>(State.enemies)) // copy, enemies can die during their own turn
        {
            yield return new WaitForSeconds(enemyActionDelay);

            if (enemy == null || enemy.IsDead) continue;

            enemy.TakeTurn(State);

            if (CheckCombatEnd()) yield break;
        }

        StartPlayerTurn();
    }

    /// <summary> Called after a card resolved, removes whatever it killed and checks if the combat is over. </summary>
    public void AfterCardPlayed(CardPlay play)
    {
        CheckCombatEnd();
    }

    /// <summary> Removes dead enemies and ends the combat when one side is gone. Returns true if the combat ended. </summary>
    bool CheckCombatEnd()
    {
        foreach (EnemyCombat enemy in new List<EnemyCombat>(State.enemies))
        {
            if (!enemy.IsDead) continue;

            State.enemies.Remove(enemy);
            enemy.Die();
        }

        if (player.IsDead)
        {
            EndCombat(CombatPhase.Lost);
            return true;
        }

        if (State.enemies.Count == 0)
        {
            EndCombat(CombatPhase.Won);
            return true;
        }

        return false;
    }

    void EndCombat(CombatPhase result)
    {
        StopAllCoroutines();

        State.phase = result;
        DiscardHand();

        if (result == CombatPhase.Won) onCombatWon.Invoke();
        else
        {
            player.Die();
            onCombatLost.Invoke();
        }
    }

    // helpers
    /// <summary>
    /// Spawns the encounter's enemies in list order: the first one at the spawn point (front, closest to the player).
    /// State.enemies keeps that order, which is also the order enemies act in.
    /// </summary>
    void LoadEncounter()
    {
        Vector3 origin = enemySpawnPoint != null ? enemySpawnPoint.position : transform.position;

        for (int i = 0; i < encounter.enemies.Length; i++)
        {
            EnemyCombat enemyCombat = Instantiate(enemyPresenter, origin + enemySpacing * i, Quaternion.identity);
            enemyCombat.name = $"{encounter.enemies[i].name} ({i})";
            enemyCombat.Initialize(encounter.enemies[i]);
            State.enemies.Add(enemyCombat);
        }
    }

    void DiscardHand()
    {
        State.discardPile.AddRange(State.hand);
        State.hand.Clear();
        Cardbar.instance.Clear();
    }

    void ShowCardInHand(CombatCard card)
    {
        Cardbar.instance.AddCard(CardPresenter.Create(card));
    }

    /// <summary> Returns the combatant under the given screen position, or null. Combatants need a collider. </summary>
    public Combatant FindTarget(Vector2 screenPosition)
    {
        if (Camera.main == null) return null;

        if (Physics.Raycast(Camera.main.ScreenPointToRay(screenPosition), out RaycastHit hit))
            return hit.collider.GetComponentInParent<Combatant>();

        return null;
    }
}
