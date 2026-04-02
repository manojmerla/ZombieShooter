using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 10f;
    float currentHealth;

    EnemyAI enemyAI;

    void Start()
    {
        currentHealth = maxHealth;
        enemyAI = GetComponent<EnemyAI>();
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("bullet"))
        {
            currentHealth--;
            Destroy(other.gameObject);

            if (currentHealth <= 0)
            {
                enemyAI.Die();   // 👈 EnemyAI death call
            }
        }
    }
}
