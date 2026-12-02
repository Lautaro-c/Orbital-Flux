using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class KeyPickup : MonoBehaviour
{
    [SerializeField] private bool canBeTakenByDrone = false;
    [SerializeField] private bool canBeTakenByAstronaut = true;

    [Header("Floating animation")]
    [SerializeField] private float bobHeight = 0.15f;
    [SerializeField] private float bobSpeed = 2f;

    public event Action Collected;

    public bool IsCollected { get; private set; }

    private Vector3 startPosition;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (IsCollected) return;

        float offset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = startPosition + new Vector3(0f, offset, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsCollected) return;

        bool byDrone = canBeTakenByDrone && other.GetComponentInParent<DroneMovement>() != null;
        bool byAstronaut = canBeTakenByAstronaut && other.GetComponentInParent<AstronautHealth>() != null;
        if (!byDrone && !byAstronaut) return;

        IsCollected = true;

        if (Collected != null)
        {
            Collected();
        }

        gameObject.SetActive(false);
    }
}