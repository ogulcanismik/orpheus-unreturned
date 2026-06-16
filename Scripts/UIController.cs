using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    private PlayerController playerController;
    [SerializeField] private Image staminaBar;
    [SerializeField] private Image healthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = PlayerController.instance;
    }

    // Update is called once per frame
    void Update()
    {
        staminaBar.fillAmount = Mathf.Lerp(0.22f, 1f, playerController.stamina/100); 
        healthBar.fillAmount = Mathf.Lerp(0.22f, 1f, playerController.health/100);
    }
}
