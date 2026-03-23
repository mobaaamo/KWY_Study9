using UnityEngine;

public class FollowCam : MonoBehaviour
{

    [Header("카메라 설정")]
    public Transform target;

    [SerializeField] private Vector2 offest = new Vector2(0.0f, 1.0f);
    [SerializeField] private float followSpeed = 5.0f; //카메라가 따라오는 속도
    private bool followX = true;
    private bool followY = true;

    //카메라 이동
    private void LateUpdate()
    {
        if (!target) return;

        Vector3 targetPos = transform.position;

        if (followX)
        {
            targetPos.x = target.position.x + offest.x;
        }
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);
        if (followY)
        {
            targetPos.y = target.position.y + offest.y;
        }
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);
    }

}
