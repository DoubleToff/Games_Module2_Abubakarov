using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Основные настройки")]
    public Transform player;
    public float speed = 3f;
    public float detectionRange = 10f;
    public float loseRangeMultiplier = 1.5f;

    [Header("Патруль")]
    public Transform pointA;
    public Transform pointB;

    [Header("Ограничение зоны (платформа)")]
    public Transform platformCenter;
    public float platformHalfSize = 7.5f;

    private Transform currentTarget;
    private Rigidbody rb;
    private bool isChasing = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;

        AlignToGround();

        if (pointA == null || pointB == null)
        {
            Debug.LogError($"{name}: Не заданы точки PointA и PointB!");
            enabled = false;
            return;
        }

        currentTarget = pointA;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        bool playerOnPlatform = IsPlayerOnPlatform();

        if (playerOnPlatform && distanceToPlayer <= detectionRange)
            isChasing = true;
        else if (!playerOnPlatform || distanceToPlayer > detectionRange * loseRangeMultiplier)
            isChasing = false;

        if (isChasing)
            ChasePlayer();
        else
            Patrol();
    }

    private void Patrol()
    {
        if (currentTarget == null) return;

        Vector3 direction = (currentTarget.position - transform.position).normalized;
        direction.y = 0;

        Vector3 newPos = transform.position + direction * speed * Time.fixedDeltaTime;
        rb.MovePosition(newPos);

        if (direction != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction);
            rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRot, 0.2f));
        }

        if (Vector3.Distance(transform.position, currentTarget.position) < 0.3f)
            currentTarget = currentTarget == pointA ? pointB : pointA;
    }

    private void ChasePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;

        Vector3 targetPos = transform.position + direction * speed * 1.5f * Time.fixedDeltaTime;

        if (platformCenter != null)
        {
            targetPos.x = Mathf.Clamp(targetPos.x, platformCenter.position.x - platformHalfSize, platformCenter.position.x + platformHalfSize);
            targetPos.z = Mathf.Clamp(targetPos.z, platformCenter.position.z - platformHalfSize, platformCenter.position.z + platformHalfSize);
        }

        rb.MovePosition(targetPos);

        if (direction != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction);
            rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRot, 0.2f));
        }
    }

    private bool IsPlayerOnPlatform()
    {
        if (platformCenter == null) return true;

        Vector3 pos = player.position;
        return pos.x >= platformCenter.position.x - platformHalfSize &&
               pos.x <= platformCenter.position.x + platformHalfSize &&
               pos.z >= platformCenter.position.z - platformHalfSize &&
               pos.z <= platformCenter.position.z + platformHalfSize;
    }

    private void AlignToGround()
    {
        if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, 5f))
        {
            transform.position = new Vector3(
                transform.position.x,
                hit.point.y + transform.localScale.y / 2f,
                transform.position.z
            );
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player caught!");
        }
    }
}
 