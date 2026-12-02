using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class healthUI : MonoBehaviour
{
    public playerHealth playerHealth;
    public Slider healthBar;
    public TextMeshProUGUI healthText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        healthBar.value = playerHealth.currentHealth / playerHealth.maxHealth;
        healthText.text = playerHealth.currentHealth + "/" + playerHealth.maxHealth;
    }
}
