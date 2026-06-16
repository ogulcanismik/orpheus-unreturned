using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class BeforeTeleportCameraController : MonoBehaviour
{
    [SerializeField] private CinemachineCamera mainCamera;

    public float transitionDuration = 1f;

    private Coroutine offsetCoroutine;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartOffsetTransition(new Vector3(0, 1.5f, 0));
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartOffsetTransition(new Vector3(0, 3.5f, -8f));
        }
    }

    private void StartOffsetTransition(Vector3 targetOffset)
    {
        // Eğer halihazırda bir geçiş varsa onu durdur ki çakışmasın
        if (offsetCoroutine != null) StopCoroutine(offsetCoroutine);
        
        offsetCoroutine = StartCoroutine(SmoothOffset(targetOffset));
    }

    private IEnumerator SmoothOffset(Vector3 target)
    {
        Vector3 startOffset = mainCamera.GetComponent<CinemachineFollow>().FollowOffset;
        float elapsed = 0;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / transitionDuration;

            // Yumuşak başlangıç ve bitiş için (Ease In/Out)
            t = Mathf.SmoothStep(0, 1, t);

            mainCamera.GetComponent<CinemachineFollow>().FollowOffset = Vector3.Lerp(startOffset, target, t);
            yield return null;
        }

        mainCamera.GetComponent<CinemachineFollow>().FollowOffset = target;
    }
}
