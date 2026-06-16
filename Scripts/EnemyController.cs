using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Analytics;

public class EnemyController : Entity
{
    public enum EnemyState
    {
        Patrol,   // Devriye geziyor
        Chase,    // Oyuncuyu kovalıyor
        Attack,   // Saldırı menzilinde
        Death     // Öldü
    }
    public EnemyState currentState;
    protected PlayerController player;
    private NavMeshAgent agent;
    public float chaseRange = 10f;
    public float attackRange = 3f;
    public float attackCooldown = 2f;

    bool isPatroling = false;
    Vector3 patrolPoint;

    [SerializeField] protected bool inAttackCooldown = true;
    bool coroutineStarted = false;

    [SerializeField] private Animator animator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        this.health = entityData.maxHealth;

        player = PlayerController.instance;
        agent = GetComponent<NavMeshAgent>();
        currentState = EnemyState.Patrol;

        agent.updateRotation = false;
        agent.updatePosition = false;
    }


    void Update()
    {
        if (currentState.Equals(EnemyState.Death)) return;
        DecideState();

        if (agent.isActiveAndEnabled)
            switch (currentState)
            {
                case EnemyState.Patrol:
                    agent.speed = entityData.moveSpeed / 2f;
                    if (!isPatroling)
                    {
                        patrolPoint = new Vector3(transform.position.x + Random.Range(-10, 10), transform.position.y, transform.position.z + Random.Range(-10, 10));
                        agent.SetDestination(patrolPoint);
                        isPatroling = true;
                    }
                    else
                    {
                        if (Vector3.Distance(transform.position, patrolPoint) < 1f)
                        {
                            isPatroling = false;
                        }
                    }
                    break;
                case EnemyState.Chase:
                    agent.speed = entityData.moveSpeed;
                    agent.SetDestination(player.transform.position);
                    inAttackCooldown = true;
                    break;
                case EnemyState.Attack:
                    agent.speed = 0f;
                    if (!inAttackCooldown)
                    {
                        Attack();
                    }
                    else
                    {
                        if (!coroutineStarted)
                        {
                            StartCoroutine(AttackCooldown());
                            coroutineStarted = true;
                        }
                    }
                    break;
            }
        RestrictMovement();
    }

    void RestrictMovement()
    {
        if (agent.hasPath)
        {
            Vector3 nextPoint = agent.steeringTarget;
            Vector3 moveDir = (nextPoint - transform.position).normalized;
            moveDir.y = 0;

            if (moveDir.sqrMagnitude > 0.01f)
            {
                float targetAngle = Mathf.Atan2(moveDir.x, moveDir.z) * Mathf.Rad2Deg;
                float snappedAngle = Mathf.Round(targetAngle / 45f) * 45f;

                Quaternion targetRot = Quaternion.Euler(0, snappedAngle, 0);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);

                transform.position += transform.forward * agent.speed * Time.deltaTime;

                agent.nextPosition = transform.position;
            }
        }

        animator.SetFloat("LookX", transform.forward.x);
        animator.SetFloat("LookZ", transform.forward.z);
    }

    private void DecideState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
        if (distanceToPlayer <= attackRange) currentState = EnemyState.Attack;
        else if (distanceToPlayer <= chaseRange) currentState = EnemyState.Chase;
        else currentState = EnemyState.Patrol;
    }

    protected virtual void Attack()
    {
        animator.SetTrigger("AttackTrig");
        inAttackCooldown = true;
        agent.ResetPath();
        agent.SetDestination(transform.position);
        transform.LookAt(player.transform);
        player.TakeDamage(entityData.attackPower);
    }

    IEnumerator AttackCooldown()
    {
        yield return new WaitForSeconds(attackCooldown);
        inAttackCooldown = false;
        coroutineStarted = false;
    }

    public override void TakeDamage(float damage)
    {
        animator.SetTrigger("DamageTrig");
        base.TakeDamage(damage);
    }

    public override void Die()
    {
        StartCoroutine(HandleDeath());
        currentState = EnemyState.Death;
    }

    private IEnumerator HandleDeath()
    {
        animator.SetTrigger("DeathTrig");
        yield return new WaitForSeconds(1.25f);
        Destroy(gameObject);
    }


    public virtual void GetSpawned() {
        
    }


}
