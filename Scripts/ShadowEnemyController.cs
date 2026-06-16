using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class ShadowEnemyController : EnemyController
{
    bool isInvisible;
    bool isFadingIn = false;
    [SerializeField] Canvas shadowAlert;

    void Start()
    {
        shadowAlert = GameObject.Find("ShadowAlert").GetComponent<Canvas>();
        GetSpawned();
        base.Start();
    }


    void FixedUpdate()
    {
        StartCoroutine(AlertPlayer());
    }


    protected override void Attack()
    {
        if (isInvisible)
        {
            if (isFadingIn) return;
            StartCoroutine(FadeIn());
            isInvisible = false;
        }
        else if (!isFadingIn) base.Attack();
    }
    
    public override void TakeDamage(float damage)
    {
        if (isInvisible || isFadingIn)
        {
            isInvisible = false;
            StopCoroutine(FadeIn());
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
            sr.color = new Color(0, 0, 0, 1.0f);
            speed = entityData.moveSpeed;
        }    
        base.TakeDamage(damage);
    }

    private IEnumerator AlertPlayer()
    {
        while (isInvisible)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
            shadowAlert.GetComponent<CanvasGroup>().alpha = (1 / distanceToPlayer * 2) * (1 / distanceToPlayer * 2);
            yield return null;
        }

        shadowAlert.GetComponent<CanvasGroup>().alpha = 0;
    }

    private IEnumerator FadeIn()
    {
        isFadingIn = true;
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        float elapsedTime = 0f;
        float duration = 0.2f;

        while (elapsedTime < duration)
        {
            float alpha = Mathf.Lerp(0f, 1f, elapsedTime / duration);
            sr.color = new Color(0, 0, 0, alpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        sr.color = new Color(0, 0, 0, 1f); // Tam görünür hale getir
        isFadingIn = false;
    }

    public override void GetSpawned()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        sr.color = new Color(0, 0, 0, 0.0f);
        isInvisible = true;
    }


}
