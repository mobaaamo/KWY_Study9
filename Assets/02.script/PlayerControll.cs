
using System.Net.NetworkInformation;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerControll : MonoBehaviour
{
    [Header("이동/점프")]
    [SerializeField] private float moveSpeed = 3.0f;
    [SerializeField] private float jumpForce = 7.0f;

    [Header("바닥체크")]
    public Transform groundCheck; //발 밑 위치 나타내는 트랜스 폼
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer; //레이어 설정

    [SerializeField] private GameManager gameManager;


    private Rigidbody2D rb;
    private Animator playerAnim;
    private SpriteRenderer spriteRenderer;

    private float inputX;
    private bool isGround;
    private bool jumpRequested;

    //애니메이션 추가하면 다시 활성화
    private static readonly int moveSpeedHash = Animator.StringToHash("Speed");
    private static readonly int jumpHash = Animator.StringToHash("IsJumping");

    //총알 프리펩 (Tile 오류로 사용 불가) 
    //public Bullet bulletprefab;

    //[Header("총알")]
    //[SerializeField] private float fireRate = 0.2f;   
    //[SerializeField] float nextFireTime;             
    //public Transform firePoint;                     


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerAnim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    //private void Start()
    //{
    //    //풀 매니저에 총알과 이펙트 등록
    //    //Managers.Pool.CreatPool(bulletprefab, 10);
    //}

    private void Update()
    {
        //입력
        inputX = Input.GetAxisRaw("Horizontal");

        if(inputX != 0)
        {
            if(inputX < 0)
            {
                spriteRenderer.flipX = true;
            }
            else
            {
                spriteRenderer.flipX= false;
            }
        }
        if(Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            jumpRequested = true;
        }
        playerAnim.SetFloat(moveSpeedHash, Mathf.Abs(rb.velocity.x));

        // //마우스 클릭 연습
        //if (Input.GetMouseButtonDown(0))
        //{
        //    jumpRequested = true;
        //}

  

        //발사처리
        //if(Input.GetKey(KeyCode.J)&&Time.time > nextFireTime)
        //{
        //    nextFireTime = Time.time + fireRate;
        //    Fire();

        //}

        //애니메이션 동작

    }

    private void FixedUpdate()
    {
        isGround = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        rb.velocity = new Vector2(inputX *moveSpeed, rb.velocity.y);

        if (jumpRequested && isGround)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            playerAnim.SetBool(jumpHash, true);
        }
        jumpRequested = false;

        if(isGround && rb.velocity.y <= 0.05f)
        {
            playerAnim.SetBool(jumpHash, false);
        }
        //플레이어 이동
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("obstacle"))
        {
            gameManager.EndGame();
        }
        if (collision.gameObject.CompareTag("goal"))
        {
            gameManager.GameClear();
        }

        

    }
    //코인에 닿으면 코인 증가
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.gameObject.CompareTag("coin"))
    //    {
    //        gameManager.IncreaseScore(1);
    //        Destroy(collision.gameObject);
    //    }
    //}
    //발사 처리
    //void Fire()
    //{
    //    Bullet bullet = Managers.Pool.GetFromPool(bulletprefab);

    //    if (bullet != null) //플레이어 방향에 따라 공격 방향 변경
    //    {
    //        bullet.transform.position = firePoint.position;
    //        bullet.playerDir = !spriteRenderer.flipX;
    //    }

    //}
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

}
