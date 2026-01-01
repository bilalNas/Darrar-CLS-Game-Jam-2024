using UnityEngine;

public class EnemyTurret : MonoBehaviour
{
    private Transform rotatePart;
    public Transform player;
    public Transform playerHead;
    public GameObject[] projectilePrefabs;

    public Transform firePointLeft;
    public Transform firePointRight;

    public AudioClip fireSound;
    [Range(0f, 1f)] public float fireSoundVolume = 1f;

    public AudioClip rotationSound;
    [Range(0f, 1f)] public float rotationSoundVolume = 0.5f;

    public AudioClip playerDetectedSound;
    [Range(0f, 1f)] public float playerDetectedSoundVolume = 1f;

    public float detectionRange = 10f;
    public float rotationSpeed = 30f;
    public float fireInterval = 2f;
    public float rotationSmoothTime = 0.2f;
    public float projectileForce = 500f;
    public float projectileLifetime = 5f;

    private AudioSource audioSource;

    private float fireTimer = 0f;
    private int currentProjectileIndex = 0;
    private bool useLeftFirePoint = true;
    private bool isPlayingRotationSound = false;
    private bool wasPlayerInRange = false;

    void Start()
    {
        rotatePart = transform.Find("rotate");
        if (rotatePart == null)
        {
            Debug.LogError("Child named 'rotate' not found on turret.");
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("No AudioSource component found on turret GameObject.");
        }
    }

    void Update()
    {
        if (rotatePart == null || player == null || playerHead == null || firePointLeft == null || firePointRight == null)
        {
            Debug.LogWarning("Missing turret or fire point references.");
            return;
        }

        if (projectilePrefabs.Length == 0)
        {
            Debug.LogWarning("No projectile prefabs assigned");
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        Debug.Log($"[Turret] Distance to player: {distanceToPlayer:F2}");

        bool isPlayerInRange = distanceToPlayer <= detectionRange;

        if (isPlayerInRange)
        {
            if (!wasPlayerInRange || audioSource.clip != playerDetectedSound)
            {
                if (playerDetectedSound != null && audioSource != null)
                {
                    audioSource.Stop();
                    audioSource.clip = playerDetectedSound;
                    audioSource.volume = playerDetectedSoundVolume;
                    audioSource.loop = false;
                    audioSource.Play();
                    Debug.Log("[Turret] Player detected sound played.");
                }
            }

            wasPlayerInRange = true;

            Debug.Log("[Turret] Player in range. Aiming and preparing to fire.");

            Vector3 direction = (playerHead.position - rotatePart.position).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                rotatePart.rotation = Quaternion.Slerp(rotatePart.rotation, lookRotation, rotationSmoothTime);
            }

            fireTimer += Time.deltaTime;
            Debug.Log($"[Turret] Fire timer: {fireTimer:F2}/{fireInterval:F2}");
            if (fireTimer >= fireInterval)
            {
                Debug.Log("[Turret] Fire!");
                FireProjectile(useLeftFirePoint ? firePointLeft : firePointRight);
                useLeftFirePoint = !useLeftFirePoint;
                fireTimer = 0f;
            }

            if (isPlayingRotationSound)
            {
                audioSource.Stop();
                audioSource.clip = null;
                audioSource.loop = false;
                isPlayingRotationSound = false;
                Debug.Log("[Turret] Stopped rotation sound.");
            }
        }
        else
        {
            if (wasPlayerInRange)
            {
                Debug.Log("[Turret] Player exited range.");
            }

            wasPlayerInRange = false;

            Debug.Log("[Turret] Player out of range. Rotating in idle.");
            rotatePart.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

            if (rotationSound != null && !isPlayingRotationSound && audioSource != null)
            {
                audioSource.clip = rotationSound;
                audioSource.volume = rotationSoundVolume;
                audioSource.loop = true;
                audioSource.Play();
                isPlayingRotationSound = true;
                Debug.Log("[Turret] Playing rotation sound.");
            }
        }
    }

    void FireProjectile(Transform firePoint)
    {
        GameObject prefab = projectilePrefabs[currentProjectileIndex];
        Vector3 directionToHead = (playerHead.position - firePoint.position).normalized;
        Quaternion projectileRotation = Quaternion.LookRotation(directionToHead) * Quaternion.Euler(90f, 0f, 0f);
        GameObject projectile = Instantiate(prefab, firePoint.position, projectileRotation);
        Debug.Log($"[Turret] Spawned projectile: {prefab.name} at {(firePoint == firePointLeft ? "left" : "right")} point");

        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(directionToHead * projectileForce);
            Debug.Log("[Turret] Applied force to projectile");
        }
        else
        {
            Debug.LogWarning("[Turret] No Rigidbody found on projectile");
        }

        Destroy(projectile, projectileLifetime);
        Debug.Log("[Turret] Scheduled projectile destruction in " + projectileLifetime + " seconds");

        if (fireSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(fireSound, fireSoundVolume);
        }

        currentProjectileIndex = (currentProjectileIndex + 1) % projectilePrefabs.Length;
    }
}