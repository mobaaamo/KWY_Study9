using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed = 10.0f;
    [SerializeField] float liftTime = 3.0f;
    [SerializeField] float maxX = 6.0f;
    [SerializeField] int damge = 3;


    private float spawnTime;

    public bool playerDir = true;
    
    public int Damge
    {
        get { return damge; }
        private set { damge = value; }
    }
    private void OnEnable()
    {
        spawnTime = Time.time;
    }
    private void Update()
    {
        if (playerDir)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);

        }
        else
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);

        }


        if (Time.time - spawnTime >= liftTime)
        {
            ReturnPool();

        }
        if (transform.position.x > maxX)
        {
            ReturnPool();
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("enemy")) return;  //적은 태그에 enemy를 달아 놓자

        ReturnPool();
    }
    void ReturnPool()
    {
        if (PoolManager.Instance != null)
        {
            PoolManager.Instance.ReturnPool(this);
        }
    }
}
