
using UnityEngine;

public class FakeGround : MonoBehaviour
{
    private Rigidbody2D rb;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            rb.gravityScale = 20; // 낙하속도 조절
        }
    }

}
