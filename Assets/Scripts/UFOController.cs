using UnityEngine;

public class UFOController : MonoBehaviour
{
    public Transform player;
    private UFOPawn pawn;

    private void Awake()
    {
        pawn = GetComponent<UFOPawn>();
    }

    private void Start()
    {
        if (player == null)
        {
            PlayerPawn foundPlayer = FindObjectOfType<PlayerPawn>();

            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }
    }

    private void Update()
    {
        if (player == null)
        {
            Debug.LogWarning("UFO has no player target.");
            return;
        }

        if (pawn == null)
        {
            Debug.LogWarning("UFO has no UFOPawn script.");
            return;
        }

        pawn.MoveTowards(player.position);
    }
}