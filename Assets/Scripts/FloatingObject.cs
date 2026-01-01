using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    public float floatAmplitude = 0.5f;     // Max Y movement from center
    public float floatFrequency = 1.5f;       // Speed of up/down motion

    public float rotationAmplitude = 10f;   // Max rotation in degrees
    public float rotationFrequency = 0.5f;  // Speed of sway motion

    private Vector3 startPos;
    private Vector3 startRotation;
    private float offset;

    void Start()
    {
        startPos = transform.position;
        startRotation = transform.eulerAngles;
        offset = Random.Range(0f, Mathf.PI * 2); // Offset for desync
    }

    void Update()
    {
        // Vertical bobbing
        float yOffset = Mathf.Sin(Time.time * floatFrequency + offset) * floatAmplitude;
        transform.position = startPos + new Vector3(0f, yOffset, 0f);

        // Swaying rotation (Y-axis or pick other axis)
        float sway = Mathf.Sin(Time.time * rotationFrequency + offset) * rotationAmplitude;
        transform.rotation = Quaternion.Euler(startRotation.x, startRotation.y + sway, startRotation.z);
    }
}
