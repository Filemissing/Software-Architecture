using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Minimal combat UI: energy, pile sizes, turn and an End Turn button, plus a CombatantBar for every combatant.
/// It only reads CombatManager.State, nothing in the combat depends on it.
/// </summary>
public class CombatHUD : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] CombatantBar combatantBarPrefab;

    [Header("References")]
    [SerializeField] TMP_Text energyText;
    [SerializeField] TMP_Text drawPileText;
    [SerializeField] TMP_Text discardPileText;
    [SerializeField] TMP_Text exhaustPileText;
    [SerializeField] TMP_Text turnText;
    [SerializeField] Button endTurnButton;

    private void Start()
    {
        CombatManager combat = CombatManager.instance;

        endTurnButton.onClick.AddListener(combat.EndTurn);
        combat.onCombatStarted.AddListener(CreateBars);

        if (combat.State != null) CreateBars(); // combat already started before this Start ran
    }

    void CreateBars()
    {
        CombatState state = CombatManager.instance.State;

        CreateBar(state.player);
        foreach (EnemyCombat enemy in state.enemies)
            CreateBar(enemy);
    }

    void CreateBar(Combatant combatant)
    {
        CombatantBar bar = Instantiate(combatantBarPrefab, transform);
        bar.Initialize(combatant);
    }

    private void Update()
    {
        CombatManager combat = CombatManager.instance;
        CombatState state = combat != null ? combat.State : null;

        endTurnButton.interactable = combat != null && combat.IsPlayerTurn;

        if (state == null)
        {
            turnText.text = "";
            return;
        }

        energyText.text = $"Energy {state.energy}/{state.player.energyPerTurn}";
        drawPileText.text = $"Draw {state.drawPile.Count}";
        discardPileText.text = $"Discard {state.discardPile.Count}";
        exhaustPileText.text = $"Exhaust {state.exhaustPile.Count}";

        turnText.text = state.phase switch
        {
            CombatPhase.PlayerTurn => $"Turn {state.turn}",
            CombatPhase.EnemyTurn => "Enemy turn",
            CombatPhase.Won => "Victory",
            CombatPhase.Lost => "Defeat",
            _ => "",
        };
    }
}
