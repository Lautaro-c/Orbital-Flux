using UnityEngine;

[RequireComponent(typeof(BlackHole))]
public class BlackHoleRing : MonoBehaviour
{
    [Header("Shape")]
    [SerializeField] private float ringRadiusMultiplier = 1.15f;
    [SerializeField] private float wobbleAmount = 0.12f;
    [SerializeField] private float wobbleSpeed = 1.6f;
    [SerializeField] private int points = 72;

    [Header("Look")]
    [SerializeField] private float lineWidth = 0.09f;
    [SerializeField] private float glowWidth = 0.4f;
    [SerializeField] private Color ringColor = Color.white;
    [SerializeField] private float glowPulseSpeed = 3f;
    [Tooltip("Must be above the Core (5) so the ring is not hidden by it.")]
    [SerializeField] private int sortingOrder = 6;
    [SerializeField] private Material lineMaterial;

    private BlackHole blackHole;
    private LineRenderer ring;
    private LineRenderer glow;
    private Vector3[] positions;

    private void Awake()
    {
        blackHole = GetComponent<BlackHole>();
        positions = new Vector3[points];

        glow = CreateLine("RingGlow", glowWidth, sortingOrder - 1);
        ring = CreateLine("Ring", lineWidth, sortingOrder);
    }

    private LineRenderer CreateLine(string objectName, float width, int order)
    {
        GameObject child = new GameObject(objectName);
        child.transform.SetParent(transform, false);

        LineRenderer line = child.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = points;
        line.startWidth = width;
        line.endWidth = width;
        line.numCornerVertices = 4;
        line.sortingOrder = order;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;

        if (lineMaterial != null)
        {
            line.sharedMaterial = lineMaterial;
        }
        else
        {
            line.material = new Material(Shader.Find("Sprites/Default"));
        }

        return line;
    }

    private void Update()
    {
        float baseRadius = blackHole.Horizon * ringRadiusMultiplier;
        float time = Time.time * wobbleSpeed;

        for (int i = 0; i < points; i++)
        {
            float angle = (float)i / points * Mathf.PI * 2f;
            float wave = Mathf.Sin(angle * 3f + time) * 0.5f
                       + Mathf.Sin(angle * 5f - time * 1.3f) * 0.3f
                       + Mathf.Sin(angle * 2f + time * 0.7f) * 0.2f;

            float radius = baseRadius * (1f + wobbleAmount * wave);
            positions[i] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
        }

        ring.SetPositions(positions);
        glow.SetPositions(positions);

        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * glowPulseSpeed);
        Color glowColor = ringColor;
        glowColor.a = Mathf.Lerp(0.12f, 0.35f, pulse);
        glow.startColor = glowColor;
        glow.endColor = glowColor;

        ring.startColor = ringColor;
        ring.endColor = ringColor;
    }
}