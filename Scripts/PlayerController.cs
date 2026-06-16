using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : Entity
{
    private Rigidbody rb;
    [SerializeField] private Animator animator;
    public static PlayerController instance;
    public float stamina = 100;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = entityData.maxHealth;
        speed = entityData.moveSpeed;

        rb = GetComponent<Rigidbody>();
    }


    bool dashRequested = false;
    bool attackRequested = false;

    // Update is called once per frame
    void FixedUpdate()
    {
        //if (GameManagerScript.Instance.currentState != GameManagerScript.GameState.Playing) return;
        if (canDash && dashRequested && stamina>=20f) StartCoroutine(HandleDash());

        if (attackRequested && stamina>=8f) HandleAttack();
        if (!isDashing) HandleBlock();
    }

    void Update()
    {
        if (!isDashing) HandleMovement();

        if (canDash && Input.GetKeyDown(KeyCode.Space) && stamina >= 20f)
        {
            dashRequested = true;
        }

        if (Input.GetMouseButtonDown(0) && stamina >= 8f)
        {
            attackRequested = true;
        }
    }

    private void HandleMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        HandleRun();

        Vector3 movementDirection = new Vector3(moveX, 0f, moveY).normalized;

        if (movementDirection.magnitude > 0.1f)
        {
            Vector3 targetVelocity = movementDirection * speed;
            targetVelocity.y = rb.linearVelocity.y;

            rb.linearVelocity = targetVelocity;

            transform.LookAt(transform.position + movementDirection);
        }
        else
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }

        animator.SetBool("WalkLeft", rb.linearVelocity.x < -0.01f);
        animator.SetBool("WalkRight", rb.linearVelocity.x > 0.01f);
        animator.SetBool("WalkFront", rb.linearVelocity.z < -0.01f);
        animator.SetBool("WalkBack", rb.linearVelocity.z > 0.01f);
        animator.SetBool("Idle", !((Math.Abs(rb.linearVelocity.x) > 0.01f) || (Math.Abs(rb.linearVelocity.z) > 0.01f)));

        animator.SetFloat("AttackX", transform.forward.x);
        animator.SetFloat("AttackZ", transform.forward.z);

    }



    [Header("Dash Configuration")]
    public float dashSpeed = 20f;     // Dash hızı
    public float dashTime = 0.2f;      // Dash ne kadar sürecek (saniye)
    public float dashCooldown = 1f;    // Dash bekleme süresi
    private bool isDashing = false;    // Şu an dash yapıyor mu?
    private bool canDash = true;        // Dash atabilir mi?


    IEnumerator HandleDash()
    {
        canDash = false;
        isDashing = true;

        animator.SetTrigger("DashTrig");

        stamina -= 20f;
        rb.linearVelocity = transform.forward * dashSpeed;
        yield return new WaitForSeconds(dashTime);

        isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;

        dashRequested = false;
    }

    private void HandleRun()
    {
        bool isMoving = rb.linearVelocity.magnitude > 0.1f; // moveInput'u yukarıda tanımlamalısın
        bool isTryingToRun = Input.GetKey(KeyCode.LeftShift) && isMoving && stamina > 0;

        if (isTryingToRun)
        {
            speed = entityData.moveSpeed * 2f;
            stamina -= 10f * Time.deltaTime;
        }
        else
        {
            speed = entityData.moveSpeed;

            if (stamina < 100)
                stamina += 5f * Time.deltaTime;
        }

        stamina = Mathf.Clamp(stamina, 0f, 100f);
    }




    //COMBAT


    private void HandleAttack()
    {
        animator.SetTrigger("AttackTrig");

        stamina -= 4f;
        Attack();
        StartCoroutine(Knockback());

        attackRequested = false;
    }

    private void Attack()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, 3f))
        {
            Debug.Log("Hit: " + hit.collider.name);
            Entity target = hit.collider.GetComponent<Entity>();
            if (target != null)
            {
                target.TakeDamage(entityData.attackPower);
            }
        }
    }

    private IEnumerator Knockback()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, 3f))
        {
            Debug.Log("Knockback: " + hit.collider.name);
            Rigidbody targetRb = hit.collider.GetComponent<Rigidbody>();
            NavMeshAgent targetAgent = hit.collider.GetComponent<NavMeshAgent>();
            if (targetRb != null)
            {
                Vector3 knockbackDirection = (hit.collider.transform.position - transform.position).normalized;
                targetAgent.enabled = false;
                targetRb.isKinematic = false;

                targetRb.AddForce(knockbackDirection * entityData.attackPower * 2f, ForceMode.Impulse);

                yield return new WaitForSeconds(0.2f);

                targetAgent.enabled = true;
                targetRb.isKinematic = true;
            }
        }
    }

    bool isTryingToBlock;
    private void HandleBlock()
    {
        if (Input.GetMouseButton(1))
        {
            if (stamina > 0)
            {
                stamina -= 5f * Time.deltaTime;
                speed = entityData.moveSpeed * 0.5f;
                isTryingToBlock = true;
            }
        }
        else isTryingToBlock = false;
    }


    //To Die


    public override void TakeDamage(float damage)
    {
        if (isTryingToBlock)
        {
            if (stamina > 15)
            {
                damage /= 4;
                stamina -= 15;
            }
        }
        else {
            animator.SetTrigger("DamageTrig");
        }
        base.TakeDamage(damage);
        Debug.Log("Damage Blocked. " + damage);
    }

    public override void Die()
    {
        StartCoroutine(HandleDeath());
        //base.Die();
    }

    private IEnumerator HandleDeath()
    {
        animator.SetTrigger("DeathTrig");
        yield return new WaitForSeconds(2f); // Ölüm animasyonunun süresi kadar bekle
        GameManagerScript.Instance.currentState = GameManagerScript.GameState.GameOver;
    }
}
