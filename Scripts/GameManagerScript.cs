using System;
using Unity.Cinemachine;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    [SerializeField] private CinemachineCamera mainCamera;
    public enum GameState
    {
        MainMenu,
        Overworld,
        Playing,
        Paused,
        GameOver
    }

    public GameState currentState{ get; set; }

    public static GameManagerScript Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        currentState = GameState.MainMenu;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentState == GameState.Paused)
        {
            Time.timeScale = 0f; // Pause the game
        }
        else if(currentState == GameState.Playing)
        {
            Time.timeScale = 1f; // Resume the game
        }

        if (currentState == GameState.Overworld)
        {
            mainCamera.Target.TrackingTarget = GameObject.FindGameObjectWithTag("Player").transform;
        }

        if (currentState == GameState.GameOver)
        {
            SceneManager.LoadScene("Overworld", LoadSceneMode.Single);
            currentState = GameState.Overworld;
        }


    }
}
