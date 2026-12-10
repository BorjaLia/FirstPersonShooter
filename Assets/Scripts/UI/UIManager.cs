using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Health UI")]
    [SerializeField] private Slider healthSlider;
    
    [Header("Dash UI")]
    [SerializeField] private TextMeshProUGUI dashText;

    [Header("Ammo UI")]
    [SerializeField] private TextMeshProUGUI ammoText;

    [Header("Level Progress UI")]
    [SerializeField] private TextMeshProUGUI progressText;

    private PlayerHealth playerHealth;
    private PlayerShooting playerShooting;
    private PlayerMovement playerMovement;
    private IGameplayManager gameplayManager;

    private void Start()
    {
        gameplayManager = ServiceLocator.Get<IGameplayManager>();

        gameplayManager.OnLevelStarted += BindToPlayer;
        gameplayManager.OnProgressChanged += UpdateProgressUI;
    }

    private void OnDestroy()
    {
        if (gameplayManager != null)
        {
            gameplayManager.OnLevelStarted -= BindToPlayer;
            gameplayManager.OnProgressChanged -= UpdateProgressUI;
        }

        if (playerHealth != null) playerHealth.OnHealthChanged -= UpdateHealthUI;
        if (playerMovement != null) playerMovement.OnDashChange -= UpdateDashUI;
        if (playerShooting != null) playerShooting.OnAmmoChanged -= UpdateAmmoUI;
    }

    private void BindToPlayer()
    {
        playerHealth = ServiceLocator.Get<PlayerHealth>();
        playerMovement = ServiceLocator.Get<PlayerMovement>();
        playerShooting = ServiceLocator.Get<PlayerShooting>();

        playerHealth.OnHealthChanged += UpdateHealthUI;
        playerMovement.OnDashChange += UpdateDashUI;
        playerShooting.OnAmmoChanged += UpdateAmmoUI;
    }

    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (healthSlider == null) return;

        healthSlider.value = (currentHealth / maxHealth);
        
    }

    private void UpdateDashUI(bool dashReady)
    {
        Debug.Log("Dash change");
        if (dashText == null) return;

        if (dashReady)
        {
            dashText.text = "Dash ready!";
        }
        else
        {
            dashText.text = "Charging...";
        }
    }

    private void UpdateAmmoUI(int currentMag, int magCapacity, int totalReserves)
    {
        if (ammoText == null) return;
        
            ammoText.text = $"{currentMag} / {magCapacity} | {totalReserves}";
        
    }

    private void UpdateProgressUI(int enemiesDefeated, int totalEnemies)
    {
        if (progressText == null) return;
        
            //progressText.text = $"Enemies: {enemiesDefeated} / {totalEnemies}";
        
    }
}