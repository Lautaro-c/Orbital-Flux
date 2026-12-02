using UnityEngine;

public class KeyDoor : MonoBehaviour
{
    [SerializeField] private KeyPickup key;
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 4f, 0f);
    [SerializeField] private float openSpeed = 3f;

    private Vector3 openPosition;
    private bool opening;

    private void Start()
    {
        openPosition = transform.position + openOffset;

        if (key != null)
        {
            key.Collected += HandleKeyCollected;
        }
    }

    private void OnDestroy()
    {
        if (key != null)
        {
            key.Collected -= HandleKeyCollected;
        }
    }

    private void HandleKeyCollected()
    {
        opening = true;
    }

    private void Update()
    {
        if (!opening) return;

        transform.position = Vector3.MoveTowards(transform.position, openPosition, openSpeed * Time.deltaTime);
    }
}