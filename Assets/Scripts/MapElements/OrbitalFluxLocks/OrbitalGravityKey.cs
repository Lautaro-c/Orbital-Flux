using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public sealed class OrbitalGravityKey : MonoBehaviour
{
    public bool TryConsume()
    {
        if (!isActiveAndEnabled) return false;
        gameObject.SetActive(false);
        return true;
    }
}
