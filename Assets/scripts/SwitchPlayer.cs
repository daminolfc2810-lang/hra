using UnityEngine;

public class SwitchPlayer : MonoBehaviour
{
    public PlayerController[] players;
    public Transform ball;

    void Start()
    {
        // Na zaèiatku nech je aktívny prvý hráè
        SetControlledPlayer(players[0]);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) // prepnutie klávesou SPACE
        {
            SwitchToClosestPlayer();
        }
    }

    void SwitchToClosestPlayer()
    {
        PlayerController closestPlayer = null;
        float closestDistance = Mathf.Infinity;

        foreach (PlayerController player in players)
        {
            float distance = Vector2.Distance(player.transform.position, ball.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlayer = player;
            }
        }

        if (closestPlayer != null)
        {
            SetControlledPlayer(closestPlayer);
        }
    }

    void SetControlledPlayer(PlayerController activePlayer)
    {
        foreach (PlayerController player in players)
        {
            player.isControlled = false;
        }

        activePlayer.isControlled = true;
    }
}
