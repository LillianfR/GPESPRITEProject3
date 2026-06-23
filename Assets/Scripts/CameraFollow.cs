using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Offset Direction")]
    public Vector3 offsetDirection = new Vector3(0f, 0.5f, -1f);

    [Header("Offset Distance")]
    public float offsetDistance = 10f;
    public float minOffsetDistance = 5f;
    public float maxOffsetDistance = 20f;
    public float zoomSpeed = 5f;

    [Header("Look Ahead")]
    public float lookAheadDistance = 5f;

    [Header("Smoothing")]
    public float smoothSpeed = 5f;

    private void LateUpdate()
    {
        if (target == null) return;

        if (Input.GetKey(KeyCode.O))
        {
            offsetDistance += zoomSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.L))
        {
            offsetDistance -= zoomSpeed * Time.deltaTime;
        }

        offsetDistance = Mathf.Clamp(offsetDistance, minOffsetDistance, maxOffsetDistance);

        Vector3 direction = offsetDirection.normalized;
        Vector3 desiredPosition = target.position + target.TransformDirection(direction) * offsetDistance;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        Vector3 lookPoint = target.position + target.forward * lookAheadDistance;
        transform.LookAt(lookPoint);
    }
}