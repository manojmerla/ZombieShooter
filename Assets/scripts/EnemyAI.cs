using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float patrolSpeed = 2f;

    [Header("Chase")]
    public float chaseRange = 8f;
    public float chaseSpeed = 4f;

    [Header("Attack")]
    public float attackRange = 1.5f;
    public float attackDamage = 10f;
    public float damageCooldown = 1f;

    [Header("Rotation")]
    public float rotationSpeed = 6f;

    [Header("References")]
    public Animator animator;
    public AudioSource chaseAudio;

    NavMeshAgent agent;
    int patrolIndex;
    bool isActive = false;
    bool isChasingAudio = false;
    bool isDead = false;
    float nextDamageTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.speed = patrolSpeed;
        Patrol();
    }

    void Update()
    {
        if (isDead || player == null) return;

        if (!isActive)
        {
            PatrolMode();
            return;
        }

        float dist = Vector3.Distance(transform.position, player.position);

        // 🔴 ATTACK
        if (dist <= attackRange)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;

            RotateTowards(player.position);
            PlayAttack();
            StopChaseAudio();

            TryDamage();
        }
        // 🟡 CHASE
        else if (dist <= chaseRange)
        {
            agent.isStopped = false;
            agent.speed = chaseSpeed;

            Vector3 targetPos = new Vector3(
                player.position.x,
                transform.position.y,
                player.position.z
            );

            agent.SetDestination(targetPos);
            RotateTowards(targetPos);

            PlayWalk();
            StartChaseAudio();
        }
        // 🟢 PATROL
        else
        {
            PatrolMode();
        }
    }

    // ----------------- PATROL -----------------
    void PatrolMode()
    {
        StopChaseAudio();
        agent.isStopped = false;
        agent.speed = patrolSpeed;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
            Patrol();

        RotateTowards(agent.steeringTarget);
        PlayWalk();
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        agent.SetDestination(patrolPoints[patrolIndex].position);
        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    // ----------------- DAMAGE -----------------
    void TryDamage()
    {
        if (Time.time < nextDamageTime) return;

        if (animator.GetCurrentAnimatorStateInfo(0).IsName("attack"))
        {
            PlayerHealth ph = player.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamage(attackDamage);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }

    // ----------------- ROTATION -----------------
    void RotateTowards(Vector3 target)
    {
        Vector3 dir = (target - transform.position).normalized;
        dir.y = 0f;

        if (dir.magnitude > 0.1f)
        {
            Quaternion rot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rot,
                Time.deltaTime * rotationSpeed
            );
        }
    }

    // ----------------- ANIMATION -----------------
    void PlayWalk()
    {
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("walk"))
            animator.Play("walk", 0);
    }

    void PlayAttack()
    {
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("attack"))
            animator.Play("attack", 0);
    }

    // ----------------- AUDIO -----------------
    void StartChaseAudio()
    {
        if (!isChasingAudio && chaseAudio != null)
        {
            chaseAudio.Play();
            isChasingAudio = true;
        }
    }

    void StopChaseAudio()
    {
        if (isChasingAudio && chaseAudio != null)
        {
            chaseAudio.Stop();
            isChasingAudio = false;
        }
    }

    // ----------------- PUBLIC -----------------
    public void ActivateEnemy(bool value)
    {
        isActive = value;
        if (!value)
        {
            StopChaseAudio();
            agent.speed = patrolSpeed;
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        StopChaseAudio();
        agent.isStopped = true;
        agent.enabled = false;

        if (animator != null)
            animator.Play("death");

        Destroy(gameObject, 2.5f);
    }
}
