using TMPro;
using UnityEngine;

public class BossHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private EnemyData bossData;
    [SerializeField] private TextMeshProUGUI bossHealthText;
    private int currentHealth;

    private void Awake()
    {
        InitializeBoss();
        UpdateHealthUI();
    }

    private void Start()
    {
        GameManager.Instance.TriggerBossHud();
    }

    public void UpdateHealthUI()
    {
        bossHealthText.SetText("BOSS HEALTH: " + currentHealth + "/" + bossData.health);
    }

    private void InitializeBoss()
    {
        if (bossData != null)
        {
            currentHealth = bossData.health;

            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.material.color = bossData.variationColor;
            }
        }
        else
        {
            Debug.Log("BossData is not assigned to this boss! Using default values.");

            currentHealth = 400;

            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
                meshRenderer.material.color = Color.red;
            }
        }
    }

    // Called by projectiles to deal damage to the enemy
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        ScoreManager.Instance.AddScore(bossData.score);
        GameManager.Instance.TriggerWin();
        Destroy(gameObject);
    }

}
