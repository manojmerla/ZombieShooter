using UnityEngine;
using UnityEngine.UI;

public class HealthSliderUI : MonoBehaviour
{
    public Slider slider;
    public PlayerHealth player;

    public Image fillImage;   // Slider → Fill area Image

    void Start()
    {
        slider.maxValue = player.maxHealth;
        slider.value = player.currentHealth;
    }

    void Update()
    {
        float healthPercent = player.currentHealth / player.maxHealth;
        slider.value = player.currentHealth;

        // Color change
        if (healthPercent > 0.6f)
            fillImage.color = Color.green;
        else if (healthPercent > 0.3f)
            fillImage.color = Color.yellow;
        else
            fillImage.color = Color.red;
    }
}
