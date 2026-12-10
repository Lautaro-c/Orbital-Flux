using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class OrbitalContactLock : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (!isActiveAndEnabled || collision.rigidbody == null) return;
        if (collision.rigidbody.TryGetComponent(out OrbitalGravityKey key) && key.TryConsume())
            gameObject.SetActive(false);
    }
}
