using UnityEngine;

[RequireComponent(typeof(BlackHole))]
public class BlackHoleParticles : MonoBehaviour
{
    [SerializeField] private ParticleSystem particles;
    [Header("Spawning")]
    [SerializeField] private float particlesPerSecond = 45f;
    [SerializeField] private int maxParticles = 600;
    [SerializeField] private Vector2 sizeRange = new Vector2(0.04f, 0.1f);
    [SerializeField] private int sortingOrder = 4;

    [Header("Motion")]
    [SerializeField] private float inwardSpeedOuter = 0.8f;
    [SerializeField] private float inwardSpeedInner = 5f;
    [SerializeField] private float orbitSpeedOuter = 15f;
    [SerializeField] private float orbitSpeedInner = 160f;

    [Header("Colors")]
    [SerializeField] private Color outerColor = new Color(0.7f, 0.5f, 1f, 1f);
    [SerializeField] private Color innerColor = new Color(1f, 0.9f, 0.7f, 1f);

    private BlackHole blackHole;
    private ParticleSystem.Particle[] buffer;

    private void Awake()
    {
        blackHole = GetComponent<BlackHole>();

        if (particles == null)
        {
            particles = GetComponentInChildren<ParticleSystem>();
        }

        if (particles == null)
        {
            Debug.LogWarning("BlackHoleParticles: add a Particle System as a child of the black hole.");
            enabled = false;
            return;
        }

        buffer = new ParticleSystem.Particle[maxParticles];
        Configure();
    }

    private void Configure()
    {
        particles.transform.localPosition = Vector3.zero;
        particles.transform.localRotation = Quaternion.identity;
        particles.transform.localScale = Vector3.one;

        ParticleSystem.MainModule main = particles.main;
        main.loop = true;
        main.playOnAwake = true;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.startLifetime = 20f;
        main.startSpeed = 0f;  
        main.startSize = new ParticleSystem.MinMaxCurve(sizeRange.x, sizeRange.y);
        main.maxParticles = maxParticles;
        main.startColor = new Color(outerColor.r, outerColor.g, outerColor.b, 0f);

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = particlesPerSecond;

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = blackHole.Radius;
        shape.radiusThickness = 0f; 
        shape.arc = 360f;

        ParticleSystemRenderer rendererComponent = particles.GetComponent<ParticleSystemRenderer>();
        rendererComponent.sortingOrder = sortingOrder;

        if (!particles.isPlaying)
        {
            particles.Play();
        }
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;  

        float horizon = blackHole.Horizon;
        float reach = Mathf.Max(0.01f, blackHole.Radius - horizon);

        int count = particles.GetParticles(buffer);
        for (int i = 0; i < count; i++)
        {
            Vector3 position = buffer[i].position;
            float distance = new Vector2(position.x, position.y).magnitude;

            if (distance <= horizon)
            {
                buffer[i].remainingLifetime = 0f;
                continue;
            }

            float closeness = Mathf.Clamp01(1f - (distance - horizon) / reach);

            float inwardSpeed = Mathf.Lerp(inwardSpeedOuter, inwardSpeedInner, closeness * closeness);
            float orbitSpeed = Mathf.Lerp(orbitSpeedOuter, orbitSpeedInner, closeness);

            float angle = Mathf.Atan2(position.y, position.x) + orbitSpeed * Mathf.Deg2Rad * dt;
            distance -= inwardSpeed * dt;

            buffer[i].position = new Vector3(Mathf.Cos(angle) * distance, Mathf.Sin(angle) * distance, 0f);

            float age = buffer[i].startLifetime - buffer[i].remainingLifetime;
            float fadeIn = Mathf.Clamp01(age / 0.7f);
            float fadeOut = Mathf.Clamp01((distance - horizon) / 1f);

            Color color = Color.Lerp(outerColor, innerColor, closeness);
            color.a = fadeIn * fadeOut;
            buffer[i].startColor = color;
        }

        particles.SetParticles(buffer, count);
    }
}