using System.Collections;
using UnityEngine;

public class SkeletonEnemyController : EnemyController
{

    public override void GetSpawned()
    {
        StartCoroutine(RiseFromGround(transform.position + new Vector3(0, 2f, 0), 1f));
    }

    private IEnumerator RiseFromGround(Vector3 targetPos, float duration)
    {
        float elapsedTime = 0;
        Vector3 startPos = transform.position;

        // Agent varsa, yükselirken hareket etmeye çalışıp titrememesi için geçici olarak kapatıyoruz
        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null) agent.enabled = false;

        while (elapsedTime < duration)
        {
            // Zaman ilerledikçe 0 ile 1 arasında bir değer oluşturur
            float t = elapsedTime / duration;

            // Hareketi daha pürüzsüz yapmak için yumuşatma (SmoothStep) ekleyebilirsin
            t = Mathf.SmoothStep(0, 1, t);

            transform.position = Vector3.Lerp(startPos, targetPos, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPos;

        // Yükselme bittiğinde Agent'ı tekrar aktif et ki oyuncuyu kovalamaya başlasın
        if (agent != null) agent.enabled = true;
    }
}
