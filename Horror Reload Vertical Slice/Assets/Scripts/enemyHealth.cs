using UnityEngine;

public class enemyHealth : MonoBehaviour
{
    public int maxHealth;
    int currentHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("bullet"))
        {
            Destroy(other.gameObject); // Destroy the bullet on collision
            currentHealth -= 10; // Reduce health by 10 when colliding with a bullet
            if (currentHealth <= 0)
            {
                Die();
            }
        }
    }

    void Die()
    {
        // Handle enemy death (e.g., destroy the enemy object, play death animation, etc.)
        Debug.Log("Enemy has died.");
        Destroy(gameObject);
    }
}
