using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private CinemachineCamera mainCamera;

    [SerializeField] private PlayerController player;
    [SerializeField] private GameObject menuContent;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float duration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManagerScript.Instance.currentState = GameManagerScript.GameState.MainMenu;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void StartGame()
    {
        StartCoroutine(Transition());
        //GameManagerScript.Instance.currentState = GameManagerScript.GameState.Overworld;
    }

    private IEnumerator Transition()
    {
        float elapsedTime = 0;

        Vector3 startPos = menuContent.transform.position;
        Vector3 targetPos = startPos + new Vector3(0, 4000, 0);
        
        Vector3 cameraStartPos = mainCamera.transform.position;
        Vector3 cameraTargetPos = mainCamera.transform.position + new Vector3(0, -80, 0);

        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;

            t = Mathf.SmoothStep(0, 1, t);

            menuContent.transform.position = Vector3.Lerp(startPos, targetPos, t);
            mainCamera.transform.position = Vector3.Lerp(cameraStartPos, cameraTargetPos, t);
            canvasGroup.alpha = 1 - t;

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        mainCamera.Target.TrackingTarget = player.transform;
    }

}
