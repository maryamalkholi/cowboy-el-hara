using UnityEngine;
using UnityEngine.UI;

// READY: shrinks the red bar when the hero gets hurt
public class HealthBar : MonoBehaviour
{
    public Health playerHealth;
    public Image fill;

    void Update()
    {
        fill.fillAmount = (float)playerHealth.currentHealth / playerHealth.maxHealth;
    }
}
