using UnityEngine;
using UnityEngine.UI;

public class TargetingArrow : MaskableGraphic
{
    static TargetingArrow instance;

    [SerializeField] int segments = 14;
    [SerializeField, Range(0.1f, 1)] float segmentFill = 0.6f;
    [SerializeField] float thickness = 14;
    [SerializeField] float headLength = 44;
    [SerializeField] float headWidth = 48;
    [SerializeField] Color idleColor = Color.white;
    [SerializeField] Color targetColor = new Color(1f, 0.35f, 0.3f);

    Vector2 start;
    Vector2 end;

    public static TargetingArrow Show(Transform canvas)
    {
        if (instance == null)
        {
            GameObject arrowObject = new GameObject("Targeting Arrow", typeof(RectTransform));
            arrowObject.transform.SetParent(canvas, false);

            RectTransform rect = (RectTransform)arrowObject.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;

            instance = arrowObject.AddComponent<TargetingArrow>();
            instance.raycastTarget = false;
        }

        instance.gameObject.SetActive(true);
        instance.transform.SetAsLastSibling();
        return instance;
    }

    public static void Hide()
    {
        if (instance != null) instance.gameObject.SetActive(false);
    }

    public void SetPoints(Vector2 startScreen, Vector2 endScreen, bool hasTarget)
    {
        start = startScreen;
        end = endScreen;
        color = hasTarget ? targetColor : idleColor;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Vector2 from = ToLocal(start);
        Vector2 to = ToLocal(end);
        if ((to - from).sqrMagnitude < 1) return;

        Vector2 control = new Vector2(from.x, to.y);
        Vector2 direction = (to - Bezier(from, control, to, 0.9f)).normalized;
        if (direction == Vector2.zero) direction = Vector2.up;

        Vector2 lineEnd = to - direction * headLength;
        for (int i = 0; i < segments; i++)
        {
            float t0 = (float)i / segments;
            float t1 = (i + segmentFill) / segments;
            AddQuad(vh, Bezier(from, control, lineEnd, t0), Bezier(from, control, lineEnd, t1), thickness);
        }

        Vector2 side = new Vector2(-direction.y, direction.x) * headWidth / 2;
        int index = vh.currentVertCount;
        vh.AddVert(to, color, Vector2.zero);
        vh.AddVert(lineEnd + side, color, Vector2.zero);
        vh.AddVert(lineEnd - side, color, Vector2.zero);
        vh.AddTriangle(index, index + 1, index + 2);
    }

    Vector2 ToLocal(Vector2 screenPoint)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, null, out Vector2 local);
        return local;
    }

    static Vector2 Bezier(Vector2 a, Vector2 b, Vector2 c, float t) => Vector2.Lerp(Vector2.Lerp(a, b, t), Vector2.Lerp(b, c, t), t);

    void AddQuad(VertexHelper vh, Vector2 a, Vector2 b, float width)
    {
        Vector2 offset = new Vector2(-(b - a).normalized.y, (b - a).normalized.x) * width / 2;
        int index = vh.currentVertCount;
        vh.AddVert(a + offset, color, Vector2.zero);
        vh.AddVert(b + offset, color, Vector2.zero);
        vh.AddVert(b - offset, color, Vector2.zero);
        vh.AddVert(a - offset, color, Vector2.zero);
        vh.AddTriangle(index, index + 1, index + 2);
        vh.AddTriangle(index, index + 2, index + 3);
    }
}
