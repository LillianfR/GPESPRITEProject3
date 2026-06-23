using UnityEngine;

public class UFOPawn : MonoBehaviour
{
    public float moveSpeed = 5f;

    // Move toward a target position (NO physics, per assignment)
    public void MoveTowards(Vector3 targetPosition)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }
}