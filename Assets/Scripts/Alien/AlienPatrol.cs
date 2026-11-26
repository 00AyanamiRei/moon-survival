using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AlienPatrol : MonoBehaviour
{
    [Header("Patrol Settings")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float waypointRadius = 0.5f;
    [SerializeField] private float hoverHeight = 2.5f;
    [SerializeField] private float rotationSpeed = 3f;

    [Header("Aggro Settings")]
    [SerializeField] private float aggroRadius = 10f;
    [SerializeField] private float deaggroRadius = 15f;
    [SerializeField] private float chaseSpeed = 6f;
    [SerializeField] private float stopDistance = 0.5f;

    [Header("Waypoints")]
    [SerializeField] private bool autoGenerateWaypoints = true;
    [SerializeField] private int autoWaypointCount = 6;
    [SerializeField] private float patrolAreaSize = 50f;

    [Header("Attack Settings")]
    [SerializeField] private float attackStartDistance = 5f;
    [SerializeField] private float attackStopDistance = 1f;
    [SerializeField] private float ramSpeed = 10f;
    [SerializeField] private float attackCooldown = 25f;
    [SerializeField] private float postAttackBackDistance = 10f;
    [SerializeField] private float postAttackHoldTime = 1.5f;

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 70f;
    [SerializeField] private float knockbackUpForce = 30f;

    private int currentWaypoint = 0;
    private float attackCooldownTimer = 0f;
    private Vector3[] patrolPoints;
    private Transform player;
    private bool isAggro = false;
    private bool isAttacking = false;

    private int attackPhase = 0;
    private Vector3 lastAttackDir = Vector3.zero;
    private float postAttackTimer = 0f;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        DifficultySettings diffSettings = FindObjectOfType<DifficultySettings>();
        if (diffSettings != null)
        {
            DifficultySettings.DifficultyConfig difficulty = diffSettings.GetDifficultyConfig();
            moveSpeed *= difficulty.alienSpeed;
            chaseSpeed *= difficulty.alienSpeed;
            ramSpeed *= difficulty.alienSpeed;
            Debug.Log($"[AlienPatrol] Applied speed multiplier: {difficulty.alienSpeed}x");
        }

        Collider[] cols = GetComponentsInChildren<Collider>();
        if (cols.Length == 0)
        {
            SphereCollider sphere = gameObject.AddComponent<SphereCollider>();
            sphere.radius = 0.8f;
            sphere.isTrigger = true;
        }
        else
        {
            foreach (Collider col in cols)
                col.isTrigger = true;
        }

        if (autoGenerateWaypoints)
            GenerateWaypoints();
    }

    private void GenerateWaypoints()
    {
        patrolPoints = new Vector3[autoWaypointCount];

        for (int i = 0; i < autoWaypointCount; i++)
        {
            float randomX = Random.Range(-patrolAreaSize / 2f, patrolAreaSize / 2f);
            float randomZ = Random.Range(-patrolAreaSize / 2f, patrolAreaSize / 2f);

            float terrainY = GetTerrainHeight(randomX, randomZ) + hoverHeight;

            patrolPoints[i] = new Vector3(randomX, terrainY, randomZ);

            Debug.Log($"[AlienPatrol] Waypoint {i}: ({randomX:F1}, {terrainY:F1}, {randomZ:F1})");
        }
    }

    private float GetTerrainHeight(float x, float z)
    {
        Ray ray = new Ray(new Vector3(x, 500f, z), Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
            return hit.point.y;
        return 0f;
    }

    private void Update()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive) return;

        if (attackCooldownTimer > 0) attackCooldownTimer -= Time.deltaTime;

        if (player != null)
        {
            float dist = Vector3.Distance(transform.position, player.position);

            if (isAggro && dist > deaggroRadius)
            {
                isAggro = false;
                Debug.Log($"[AlienPatrol] 😴 ДЕАГРО - гравець далеко ({dist:F1}м)");
            }
            else if (!isAggro && dist < aggroRadius)
            {
                isAggro = true;
                Debug.Log($"[AlienPatrol] 👀 АГРО - гравець близько ({dist:F1}м)");
            }
        }
        else
        {
            Debug.LogError("[AlienPatrol] Player is NULL!");
        }

        if (isAggro)
        {
            ChaseAndAttackPlayer();
        }
        else
        {
            if (isAttacking)
                Debug.Log("[AlienPatrol] 🛑 Припинення атаки - повернення до патролю");

            attackPhase = 0;
            postAttackTimer = 0f;
            isAttacking = false;
            MoveToWaypoint();
        }

        RotateSmoothly();
    }

    private void ChaseAndAttackPlayer()
    {
        if (player == null) return;

        Vector3 playerPos = player.position;
        float dist = Vector3.Distance(transform.position, playerPos);

        if (attackPhase == 0)
        {
            if (attackCooldownTimer > 0)
            {
                MoveToWaypoint();
                return;
            }

            if (dist > attackStopDistance)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    playerPos,
                    (dist > attackStartDistance ? chaseSpeed : ramSpeed) * Time.deltaTime
                );
            }
            else
            {
                Debug.Log($"[AlienPatrol] 💥 УДАР!");
                KnockbackPlayer(player.gameObject);
                lastAttackDir = (playerPos - transform.position).normalized;
                attackPhase = 2;
                postAttackTimer = postAttackHoldTime;
                attackCooldownTimer = attackCooldown;
                isAttacking = true;
            }
            return;
        }

        if (attackPhase == 2)
        {
            postAttackTimer -= Time.deltaTime;

            float terrainY = GetTerrainHeight(transform.position.x, transform.position.z) + hoverHeight;
            Vector3 backPos = transform.position - lastAttackDir * postAttackBackDistance;
            backPos.y = terrainY;

            transform.position = Vector3.MoveTowards(transform.position, backPos, ramSpeed * Time.deltaTime);

            if (postAttackTimer <= 0)
            {
                attackPhase = 0;
                isAttacking = false;
            }
        }
    }

    private void MoveToWaypoint()
    {
        Vector3 target = patrolPoints[currentWaypoint];
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < waypointRadius)
            currentWaypoint = (currentWaypoint + 1) % patrolPoints.Length;
    }

    private void RotateSmoothly()
    {
        Vector3 target = isAggro && player != null
            ? player.position
            : patrolPoints[currentWaypoint];

        Vector3 direction = (target - transform.position).normalized;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void KnockbackPlayer(GameObject playerObj)
    {
        Rigidbody playerRb = playerObj.GetComponent<Rigidbody>();
        if (playerRb == null)
        {
            Debug.LogError("[AlienPatrol] Player Rigidbody is NULL!");
            return;
        }

        Vector3 knockbackDir = (playerObj.transform.position - transform.position).normalized;
        knockbackDir = new Vector3(knockbackDir.x, 0, knockbackDir.z).normalized;

        if (knockbackDir.sqrMagnitude < 0.1f)
            knockbackDir = -transform.forward;

        playerRb.linearVelocity = Vector3.zero;
        playerRb.AddForce(knockbackDir * knockbackForce + Vector3.up * knockbackUpForce, ForceMode.Impulse);

        Debug.Log($"[AlienPatrol] РАМ! Напрямок: {knockbackDir}, Сила: {knockbackForce}");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, aggroRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, deaggroRadius);

        Gizmos.color = new Color(0.5f, 0.5f, 1f, 0.3f);  // Light blue
        Vector3 areaSize = new Vector3(patrolAreaSize, 50f, patrolAreaSize);
        Gizmos.DrawWireCube(Vector3.zero, areaSize);

        if (patrolPoints == null) return;
        Gizmos.color = Color.red;
        for (int i = 0; i < patrolPoints.Length; i++)
        {
            Gizmos.DrawSphere(patrolPoints[i], 0.3f);
            Gizmos.DrawLine(patrolPoints[i], patrolPoints[(i + 1) % patrolPoints.Length]);
        }
    }
}
