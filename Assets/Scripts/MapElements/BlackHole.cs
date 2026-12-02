using System.Collections.Generic;
using UnityEngine;

public class BlackHole : MonoBehaviour
{
    [Header("Gravity")]
    [SerializeField] private float pull = 15f;
    [SerializeField] private float radius = 7.5f;
    [SerializeField] private float horizon = 0.9f;
    [SerializeField, Range(0f, 1f)] private float droneFactor = 0.5f;
    [SerializeField] private float droneGraceSeconds = 1f;
    [SerializeField] private bool destroyOtherBodies = true;

    [Header("Visuals")]
    [SerializeField] private Transform haloVisual;
    [SerializeField] private Transform coreVisual;

    private readonly Collider[] buffer = new Collider[96];
    private readonly HashSet<Rigidbody> alreadyHandled = new HashSet<Rigidbody>();
    public float Radius => radius;
    public float Horizon => horizon;

    private void Awake()
    { 
        if (haloVisual != null)
        {
            haloVisual.localScale = new Vector3(radius * 2f, radius * 2f, 1f);
        }

        if (coreVisual != null)
        {
            coreVisual.localScale = new Vector3(horizon * 2f, horizon * 2f, 1f);
        }
    }

    private void FixedUpdate()
    {
        Vector3 center = transform.position;
        int count = Physics.OverlapSphereNonAlloc(center, radius, buffer, ~0, QueryTriggerInteraction.Ignore);
        alreadyHandled.Clear();

        for (int i = 0; i < count; i++)
        {
            Rigidbody body = buffer[i].attachedRigidbody;
            if (body == null || body.isKinematic) continue;

            if (!alreadyHandled.Add(body)) continue;

            Vector3 toCenter = center - body.worldCenterOfMass;
            toCenter.z = 0f;
            float distance = toCenter.magnitude;
            if (distance < 0.0001f) continue;

            if (distance < horizon)
            {
                Swallow(body);
                continue;
            }

            float reach = Mathf.Max(0.01f, radius - horizon);
            float t = Mathf.Clamp01(1f - (distance - horizon) / reach);
            float acceleration = pull * t * t;

            if (body.GetComponent<DroneMovement>() != null)
            {
                acceleration *= droneFactor;
            }

            body.AddForce(toCenter / distance * acceleration, ForceMode.Acceleration);
        }
    }

    private void Swallow(Rigidbody body)
    {
        AstronautHealth astronaut = body.GetComponentInParent<AstronautHealth>();
        if (astronaut != null)
        {
            astronaut.Kill("Swallowed by the black hole");
            return;
        }

        if (body.GetComponent<DroneMovement>() != null)
        {
            if (Time.timeSinceLevelLoad < droneGraceSeconds) return;

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.Fail("Your drone was swallowed by the black hole");
            }
            return;
        }

        if (destroyOtherBodies)
        {
            Destroy(body.gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.6f, 0.3f, 1f, 1f);
        Gizmos.DrawWireSphere(transform.position, radius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, horizon);
    }
}