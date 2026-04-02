using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;

    public CameraShake cameraShake;
    public GameObject youDiedPanel;   // 👈 UI panel

    void Start()
    {
        currentHealth = maxHealth;
        youDiedPanel.SetActive(false);
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (cameraShake != null)
            cameraShake.Shake();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("YOU DIED");

        youDiedPanel.SetActive(true);  // 👈 open panel
        Time.timeScale = 0f;           // 👈 game pause (optional)
    }
}
