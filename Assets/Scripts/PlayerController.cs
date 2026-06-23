using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public PlayerPawn pawn;
    public GameObject projectilePrefab;
    public Transform firePoint;

    private float moveInput;
    private float yawInput;
    private float pitchInput;
    private float rollInput;

    private void Awake()
    {
        if (pawn == null)
        {
            pawn = GetComponent<PlayerPawn>();
        }
    }

    private void Update()
    {
        moveInput = Input.GetAxis("Vertical");
        yawInput = Input.GetAxis("Horizontal");

        pitchInput = 0f;
        rollInput = 0f;

        if (Input.GetKey(KeyCode.Z)) pitchInput = 1f;
        if (Input.GetKey(KeyCode.X)) pitchInput = -1f;

        if (Input.GetKey(KeyCode.Q)) rollInput = 1f;
        if (Input.GetKey(KeyCode.E)) rollInput = -1f;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Quit Game");
            Application.Quit();
        }
    }

    private void FixedUpdate()
    {
        if (pawn == null) return;

        pawn.Move(moveInput);
        pawn.RotateYaw(yawInput);
        pawn.RotatePitch(pitchInput);
        pawn.RotateRoll(rollInput);
    }

    private void Shoot()
    {
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("Projectile prefab or FirePoint missing.");
            return;
        }

        Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);

        Debug.Log("Shoot function called.");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayShootSound();
        }
        else
        {
            Debug.LogWarning("GameManager.Instance is missing.");
        }
    }
}