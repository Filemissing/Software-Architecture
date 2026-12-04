using System.Linq;
using TMPro;
using UnityEngine;

public class CombatantBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] RectTransform fill;
    [SerializeField] TMP_Text healthText;
    [SerializeField] GameObject blockRoot;
    [SerializeField] TMP_Text blockText;
    [SerializeField] TMP_Text intentText;
    [SerializeField] TMP_Text powersText;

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
        if (combatant == null)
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
            intentText.text = enemy.DescribeIntent(CombatManager.instance.State);

        if (powersText != null)
            powersText.text = string.Join("  ", combatant.Powers.Select(power => power.StackType == PowerStackType.Counter ? $"{power.Title} {power.Amount}" : power.Title));

        // follow the combatant
        Camera cam = Camera.main;
        if (cam == null) return;

        Bounds bounds = combatantRenderer != null ? combatantRenderer.bounds : new Bounds(combatant.transform.position, Vector3.zero);

        transform.position = (Vector2)cam.WorldToScreenPoint(new Vector3(bounds.center.x, bounds.min.y, bounds.center.z)) + barOffset;

        if (intentText != null)
            intentText.rectTransform.position = (Vector2)cam.WorldToScreenPoint(new Vector3(bounds.center.x, bounds.max.y, bounds.center.z)) + intentOffset;
    }
}
