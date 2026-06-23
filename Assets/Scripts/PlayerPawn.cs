using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerPawn : MonoBehaviour
{
    public float moveForce = 100f;
    public float rotationSpeed = 60f;

    private Rigidbody rb;
    private LevelData levelData;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        levelData = FindObjectOfType<LevelData>();

        rb.useGravity = true;
        rb.linearDamping = 1f;
        rb.angularDamping = 3f;
    }

    private void FixedUpdate()
    {
        ClampYPosition();
    }

    public void Move(float forward)
    {
        rb.AddForce(transform.forward * forward * moveForce, ForceMode.Force);
    }

    public void RotateYaw(float amount)
    {
        transform.Rotate(Vector3.up * amount * rotationSpeed * Time.deltaTime, Space.Self);
    }

    public void RotatePitch(float amount)
    {
        transform.Rotate(Vector3.right * amount * rotationSpeed * Time.deltaTime, Space.Self);
    }

    public void RotateRoll(float amount)
    {
        transform.Rotate(Vector3.forward * -amount * rotationSpeed * Time.deltaTime, Space.Self);
    }

    private void ClampYPosition()
    {
        if (levelData == null)
        {
            levelData = FindObjectOfType<LevelData>();
            if (levelData == null) return;
        }

        float maxY = levelData.maxPlayerY;

        if (rb.position.y > maxY)
        {
            rb.position = new Vector3(rb.position.x, maxY, rb.position.z);
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        }
    }
}