using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SC_EnemyAI : MonoBehaviour
{
 

    public enum EnemyState
    {
        Patrol,
        Chase,
        Attack,
        Search,
        Investigate
    }

    [Header("State")]
    [SerializeField] private EnemyState currentState;
    [SerializeField] private float hp = 15;
    [SerializeField] private int damage = 3;
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 4.5f;
    
    [Space(50)]

    [Header("References")]
    public Transform player;
    private NavMeshAgent agent;

    [Header("Vision")]
    public float viewDistance = 15f;
    public float viewAngle = 140f;
    public float closeDetectDistance = 2.5f;
    public LayerMask visionMask;

    [Header("Movement")]

    public float patrolRadius = 12f;

    [Header("Attack")]
    public float attackDistance = 2f;
    [SerializeField] private float attackCooldown = 0.5f;

    [Header("Search")]
    public float searchTime = 4f;
    public float losePlayerTime = 2f;

    [Header("Anim")]
    [SerializeField] private Animator anim;


    private Vector3 patrolPoint;
    private Vector3 lastPlayerPosition;

    private bool isAttacking = false;
    private Coroutine attackCoroutine = null;

    private float searchTimer;
    private float loseTimer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (player == null)
            player = GameObject.Find("TPS").transform;

        SetNewPatrolPoint();
        currentState = EnemyState.Patrol;
    }

    void Update()
    {
        HandleState();
        HandleRotation();
        
    }

    //=====================
    // STATE MACHINE
    //=====================

    void HandleState()
    {
        switch (currentState)
        {
            case EnemyState.Patrol:
                Patrol();
                break;

            case EnemyState.Chase:
                Chase();
                break;

            case EnemyState.Attack:
                Attack();
                break;

            case EnemyState.Search:
                Search();
                break;

            case EnemyState.Investigate:
                Investigate();
                break;
        }
    }

    //=====================
    // PATROL
    //=====================

    void Patrol()
    {
        agent.speed = walkSpeed;
        anim.SetBool("IsRunning", true);
        anim.SetFloat("Speed", 0.8f);
        if (CanSeePlayer())
        {
            currentState = EnemyState.Chase;
            return;
        }

        if (HasReachedDestination())
            SetNewPatrolPoint();
    }

    //=====================
    // CHASE
    //=====================

    void Chase()
    {
        agent.speed = runSpeed;
        anim.SetBool("IsRunning", true);
        anim.SetFloat("Speed", 1.2f);
        agent.SetDestination(player.position);

        float distance = Vector3.Distance(transform.position, player.position);

        if (CanSeePlayer())
        {
            lastPlayerPosition = player.position;
            loseTimer = losePlayerTime;
        }
        else
        {
            loseTimer -= Time.deltaTime;

            if (loseTimer <= 0)
            {
                currentState = EnemyState.Search;
                searchTimer = searchTime;
                agent.SetDestination(lastPlayerPosition);
                return;
            }
        }

        if (distance <= attackDistance)
        {
            currentState = EnemyState.Attack;
        }
    }

    //=====================
    // ATTACK
    //=====================

    void Attack()
    {
        // Останавливаем движение
        agent.isStopped = true;
        anim.SetBool("IsRunning", false);

        float distance = Vector3.Distance(transform.position, player.position);

        // Если игрок слишком далеко - выходим из атаки и преследуем
        if (distance > attackDistance)
        {
            agent.isStopped = false;
            currentState = EnemyState.Chase;
            StopAttackIfNeeded();
            return;
        }

        // Если потеряли игрока из виду - ищем
        if (!CanSeePlayer())
        {
            agent.isStopped = false;
            currentState = EnemyState.Search;
            searchTimer = searchTime;
            StopAttackIfNeeded();
            return;
        }

        // Запускаем атаку, если ещё не атакуем и игрок в зоне атаки
        if (!isAttacking && distance <= attackDistance)
        {
            if (attackCoroutine != null)
                StopCoroutine(attackCoroutine);
            attackCoroutine = StartCoroutine(AttackRoutine());
        }
    }

    void StopAttackIfNeeded()
    {
        if (isAttacking)
        {
            isAttacking = false;
            if (attackCoroutine != null)
            {
                StopCoroutine(attackCoroutine);
                attackCoroutine = null;
            }
            anim.ResetTrigger("Attack");
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;

        // Поворачиваемся к игроку перед атакой
        yield return StartCoroutine(RotateToPlayer());

        // Проверяем, что игрок всё ещё в зоне атаки
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= attackDistance && CanSeePlayer())
        {
            // Запускаем анимацию атаки
            anim.SetTrigger("Attack");

            // Ждём момент нанесения удара
            float hitDelay = 0.3f;
            yield return new WaitForSeconds(hitDelay);

            // Ещё раз проверяем, что игрок не ушёл из зоны атаки
            distance = Vector3.Distance(transform.position, player.position);
            if (distance <= attackDistance && CanSeePlayer())
            {
                DealDamage();
            }

            // Ждём окончания анимации
            float attackAnimLength = GetCurrentAnimationLength("Attack");
            yield return new WaitForSeconds(attackAnimLength - hitDelay);

            // Кулдаун между атаками
            yield return new WaitForSeconds(attackCooldown);
        }

        isAttacking = false;
        attackCoroutine = null;
    }

    IEnumerator RotateToPlayer()
    {
        float rotationTime = 0.2f;
        float elapsedTime = 0;
        Quaternion startRotation = transform.rotation;

        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;
        Quaternion targetRotation = Quaternion.LookRotation(dir);

        while (elapsedTime < rotationTime)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / rotationTime;
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
            yield return null;
        }

        transform.rotation = targetRotation;
    }

    float GetCurrentAnimationLength(string animationName)
    {
        AnimationClip[] clips = anim.runtimeAnimatorController.animationClips;
        foreach (AnimationClip clip in clips)
        {
            if (clip.name.Contains(animationName))
            {
                return clip.length;
            }
        }
        return 1f;
    }

    void DealDamage()
    {
        //// Финальная проверка дистанции перед уроном
        //float distance = Vector3.Distance(transform.position, player.position);
        //if (distance <= attackDistance && CanSeePlayer())
        //{
        //    PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        //    if (playerHealth != null)
        //    {
        //        playerHealth.TakeDamage(damage);
        //        Debug.Log($"Enemy attacked! Damage: {damage}. Distance: {distance}");
        //    }
        //}
    }
    void Search()
    {
        agent.speed = runSpeed;
        anim.SetBool("IsRunning", true);
        anim.SetFloat("Speed", 1.2f);
        if (CanSeePlayer())
        {
            currentState = EnemyState.Chase;
            return;
        }

        searchTimer -= Time.deltaTime;

        if (HasReachedDestination() && searchTimer <= 0)
        {
            currentState = EnemyState.Patrol;
            SetNewPatrolPoint();
        }
    }

    //=====================
    // INVESTIGATE
    //=====================

    void Investigate()
    {
        agent.SetDestination(lastPlayerPosition);

        if (CanSeePlayer())
        {
            currentState = EnemyState.Chase;
            return;
        }

        if (HasReachedDestination())
        {
            currentState = EnemyState.Search;
            searchTimer = searchTime;
        }
    }

    //=====================
    // VISION (ЕДИНАЯ!)
    //=====================

    bool CanSeePlayer()
    {
        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 target = player.position + Vector3.up;

        Vector3 dir = target - origin;
        float distance = dir.magnitude;

        if (distance > viewDistance)
            return false;

        dir.Normalize();

        float angle = Vector3.Angle(transform.forward, dir);

        if (distance > closeDetectDistance && angle > viewAngle * 0.5f)
            return false;

        Debug.DrawRay(origin, dir * distance, Color.red);


        return true;

    }

    //=====================
    // HELPERS
    //=====================

    bool HasReachedDestination()
    {
        if (!agent.pathPending)
        {
            if (agent.remainingDistance <= agent.stoppingDistance + 0.2f)
            {
                if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f)
                    return true;
            }
        }
        return false;
    }

    void SetNewPatrolPoint()
    {
        for (int i = 0; i < 20; i++)
        {
            Vector3 random = Random.insideUnitSphere * patrolRadius + transform.position;

            if (NavMesh.SamplePosition(random, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                patrolPoint = hit.position;
                agent.SetDestination(patrolPoint);
                return;
            }
        }

        patrolPoint = transform.position;
    }

    void HandleRotation()
    {
        if (currentState == EnemyState.Attack)
            return;

        Vector3 dir = agent.velocity;

        if (dir.magnitude < 0.1f) return;

        Quaternion rot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, rot, 10 * Time.deltaTime);
    }
}