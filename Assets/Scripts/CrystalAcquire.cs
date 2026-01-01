using UnityEngine;

public class CrystalAcquire : MonoBehaviour
{
    public Transform player;               // Reference to the player
    public float moveSpeed = 2f;           // Speed of movement toward the player
    public float scaleSpeed = 1f;          // Speed of shrinking
    public float triggerDelay = 0f;        // Optional delay before triggering
    public float stopDistance = 0.5f;      // How close to get before stopping

    public bool isTriggered = false;
    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (isTriggered && player != null)
        {
            // Move toward the player
            Vector3 direction = (player.position - transform.position).normalized;
            float step = moveSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, player.position, step);

            // Shrink the crystal
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, scaleSpeed * Time.deltaTime);

            // Optionally destroy when close enough
            if (Vector3.Distance(transform.position, player.position) < stopDistance)
            {
                Destroy(gameObject); // Or disable it
            }
        }
    }

    // Call this method to trigger the behavior
    public void TriggerCrystalFall()
    {
        if (!isTriggered)
        {
            if (triggerDelay > 0f)
                Invoke(nameof(StartFall), triggerDelay);
            else
                StartFall();
        }
    }

    void StartFall()
    {
        isTriggered = true;
    }
}
