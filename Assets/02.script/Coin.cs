using UnityEngine;

public class Coin : MonoBehaviour
{
    private GameManager gameManager;
    private bool isCollected;

    public void Init(GameManager gm)
    {
        gameManager = gm;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isCollected) return;
        if (!collision.CompareTag("player")) return;
        if (gameManager == null) return;
 

            //중복방지
            isCollected = true;
            gameManager.IncreaseScore(1);
            gameObject.SetActive(false);

        
    }

}


