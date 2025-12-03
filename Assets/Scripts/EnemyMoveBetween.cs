using UnityEngine;
using System.Collections;

public class EnemyMoveBetween : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;
    public float waitTime = 1f; // ⏳ thời gian dừng giữa hai lần đổi hướng

    private Transform target;
    private bool isWaiting = false;

    void Start()
    {
        target = pointB;
    }

    void Update()
    {
        // Nếu đang trong thời gian chờ thì không di chuyển
        if (isWaiting) return;

        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // Khi đến gần điểm đích
        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            StartCoroutine(WaitAndFlip());
        }
    }

    IEnumerator WaitAndFlip()
    {
        isWaiting = true; // Bắt đầu chờ
        yield return new WaitForSeconds(waitTime); // Dừng lại waitTime giây

        // Đổi hướng
        target = target == pointA ? pointB : pointA;
        Flip();

        isWaiting = false; // Cho phép di chuyển lại
    }

    void Flip()
    {
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

    void OnDrawGizmos()
    {
        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(pointA.position, pointB.position);
        }
    }
}
