using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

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
    [SerializeField] Inventory inventory;

    [Header("Encounter")]
    [SerializeField] CombatEncounter encounter;
    [SerializeField] Transform enemySpawnPoint;
    [SerializeField] Vector3 enemySpacing = new Vector3(2.5f, 0, 0);

    [Header("Timing")]
    [SerializeField] float enemyActionDelay = 0.5f;

    [Header("Testing")]
    [SerializeField] bool startCombatOnStart;

    [Header("Events")]
    public UnityEvent onCombatStarted;
    public UnityEvent onPlayerTurnStarted;
    public UnityEvent onCombatWon;
    public UnityEvent onCombatLost;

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
        player.ClearPowers();
        LoadEncounter();

        // per-combat copies, so changes during combat don't stick to the deck
        foreach (CombatCard card in inventory.deck)
            State.drawPile.Add(card.Clone());
        CombatState.Shuffle(State.drawPile);

        onCombatStarted.Invoke();
        EventBus<CombatStarted>.Publish(new CombatStarted(State));

        StartPlayerTurn();
    }

    void StartPlayerTurn()
    {
        State.turn++;
        State.phase = CombatPhase.PlayerTurn;

        player.StartTurn(State);
        State.energy = player.CalculateEnergyPerTurn();

        foreach (EnemyCombat enemy in State.enemies)
            enemy.ChooseNextAction();

        State.DrawCards(player.CalculateCardsDrawnPerTurn());

        onPlayerTurnStarted.Invoke();
    }

    public void EndTurn()
    {
        if (!IsPlayerTurn) return;

        DiscardHand();
        player.EndTurn(State);

        if (CheckCombatEnd()) return;

        StartCoroutine(EnemyTurn());
    }

    IEnumerator EnemyTurn()
    {
        State.phase = CombatPhase.EnemyTurn;

        foreach (EnemyCombat enemy in new List<EnemyCombat>(State.enemies)) // copy, enemies can die during their turn
        {
            yield return new WaitForSeconds(enemyActionDelay);

            if (enemy == null || enemy.IsDead) continue;

            enemy.TakeTurn(State);

            if (CheckCombatEnd()) yield break;
        }

        StartPlayerTurn();
    }

    public void AfterCardPlayed(CardPlay play)
    {
        EventBus<CardPlayed>.Publish(new CardPlayed(play));
        CheckCombatEnd();
    }

    bool CheckCombatEnd()
    {
        foreach (EnemyCombat enemy in new List<EnemyCombat>(State.enemies))
        {
            if (!enemy.IsDead) continue;

            State.enemies.Remove(enemy);
            enemy.ClearPowers();
            EventBus<CombatantDied>.Publish(new CombatantDied(enemy));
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

        foreach (Combatant combatant in State.Combatants) combatant.ClearPowers();
        EventBus<CombatEnded>.Publish(new CombatEnded(State, result));

        if (result == CombatPhase.Won) onCombatWon.Invoke();
        else
        {
            player.Die();
            onCombatLost.Invoke();
        }
    }

    // helpers
    // first enemy spawns at the front and acts first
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

    public Combatant FindTarget(Vector2 screenPosition)
    {
        if (Camera.main == null) return null;

        if (Physics.Raycast(Camera.main.ScreenPointToRay(screenPosition), out RaycastHit hit))
            return hit.collider.GetComponentInParent<Combatant>();

        return null;
    }
}
