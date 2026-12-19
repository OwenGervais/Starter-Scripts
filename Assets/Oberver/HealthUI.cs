using UnityEngine;
using UnityEngine.UI;

namespace Patterns.Behavioral.Observer
{
    public class HealthUI : MonoBehaviour
    {
        [SerializeField] private PlayerHealth _playerHealth;
        [SerializeField] private Slider _healthSlider;

        private void OnEnable()
        {
            _playerHealth.OnHealthChanged += UpdateHealthUI;
        }

        private void OnDisable()
        {
            _playerHealth.OnHealthChanged -= UpdateHealthUI;
        }

        private void UpdateHealthUI(int currentHealth, int maxHealth)
        {
            _healthSlider.value = (float)currentHealth / maxHealth;
        }
    }
}