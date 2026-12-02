using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Collider))]
public class OxygenZone : MonoBehaviour
{
    public static readonly List<OxygenZone> All = new List<OxygenZone>();

    private Collider zoneCollider;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Awake()
    {
        zoneCollider = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        All.Add(this);
    }

    private void OnDisable()
    {
        All.Remove(this);
    }

    public bool Contains(Vector3 worldPoint)
    {
        worldPoint.z = zoneCollider.bounds.center.z;

        Vector3 closest = zoneCollider.ClosestPoint(worldPoint);
        return (closest - worldPoint).sqrMagnitude < 0.0001f;
    }
}