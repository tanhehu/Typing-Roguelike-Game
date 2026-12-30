using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthController : MonoBehaviour
{
    [SerializeField] private AllCharacterBase character;
    public Image healthBar;
    public float currentHealth;
    public float maxHealth;

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }

    public void ChangeHealth(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (currentHealth == 0) character.destroy?.Invoke();

        if (healthBar == null) return;
        healthBar.fillAmount = currentHealth / maxHealth;
    }
}
