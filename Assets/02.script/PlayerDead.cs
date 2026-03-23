using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDead : MonoBehaviour
{
    [SerializeField] private Transform player; 
    [SerializeField] private float deathY = -10f; // Á×´Â ±âÁØ Y ÁÂÇ¥
    [SerializeField] private GameManager gameManager;


    private void Update()
    {
        if (player.position.y < deathY)
        {
            PlayerDie();
        }
    }


    public void PlayerDie()
    {
        gameManager.EndGame();
    }
}
