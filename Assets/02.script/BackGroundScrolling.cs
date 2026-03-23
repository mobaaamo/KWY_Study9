using UnityEngine;

public class BackGroundScrolling : MonoBehaviour
{
    [Header("설정")]
    public Transform camera;

    [SerializeField] float scrollingSpeed = 0.0f;
    [SerializeField] int spritCount = 2;

    private Vector2 prevCamPos; //이전 카메라 위치
    private float spriteWidth;

    void Start()
    {
        if (!camera) camera = Camera.main.transform;
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            spriteWidth = spriteRenderer.bounds.size.x; // 월드단위의 폭을 계산
        }
    }
    private void LateUpdate() //공식임 그냥
    {
        //카메라 이동량 계산
        Vector2 delta = (Vector2)camera.position - prevCamPos;

        //이동
        transform.position += new Vector3(delta.x * scrollingSpeed, 0.0f, 0.0f);

        //이전 카메라 위치 저장
        prevCamPos = camera.position;

        float letftEdge = camera.position.x - Camera.main.orthographicSize * Camera.main.aspect;

        if (transform.position.x + spriteWidth * 0.5f < letftEdge) //네?
        {
            transform.position += Vector3.right * (spriteWidth * spritCount);
        }

    }
}
