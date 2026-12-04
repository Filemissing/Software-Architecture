using TMPro;
using UnityEngine;

/// <summary>
/// Health bar, block and (for enemies) intent for one combatant. Lives on a screen space overlay canvas
/// and follows the combatant: the bar under its feet, the intent above its head. Removes itself when the combatant is gone.
/// </summary>
public class CombatantBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] RectTransform fill;
    [SerializeField] TMP_Text healthText;
    [SerializeField] GameObject blockRoot;
    [SerializeField] TMP_Text blockText;
    [SerializeField] TMP_Text intentText;

    [Header("Layout (pixels)")]
    [SerializeField] Vector2 barOffset = new Vector2(0, -25);
    [SerializeField] Vector2 intentOffset = new Vector2(0, 30);

    Combatant combatant;
    Renderer combatantRenderer;

    public void Initialize(Combatant combatant)
    {
        this.combatant = combatant;
        combatantRenderer = combatant.GetComponentInChildren<Renderer>();

        if (intentText != null) intentText.gameObject.SetActive(combatant is EnemyCombat);

        Refresh();
    }

    private void LateUpdate()
    {
        if (combatant == null) // destroyed (enemy died)
        {
            Destroy(gameObject);
            return;
        }

        Refresh();
    }

    void Refresh()
    {
        // stats
        float fraction = combatant.maxHealth > 0 ? (float)combatant.health / combatant.maxHealth : 0;
        fill.anchorMax = new Vector2(Mathf.Clamp01(fraction), 1);
        healthText.text = $"{combatant.health}/{combatant.maxHealth}";

        blockRoot.SetActive(combatant.block > 0);
        blockText.text = combatant.block.ToString();

        if (intentText != null && combatant is EnemyCombat enemy)
            intentText.text = enemy.NextAction != null ? enemy.NextAction.Describe() : "";

        // follow the combatant
        Camera cam = Camera.main;
        if (cam == null) return;

        Bounds bounds = combatantRenderer != null ? combatantRenderer.bounds : new Bounds(combatant.transform.position, Vector3.zero);

        transform.position = (Vector2)cam.WorldToScreenPoint(new Vector3(bounds.center.x, bounds.min.y, bounds.center.z)) + barOffset;

        if (intentText != null)
            intentText.rectTransform.position = (Vector2)cam.WorldToScreenPoint(new Vector3(bounds.center.x, bounds.max.y, bounds.center.z)) + intentOffset;
    }
}
