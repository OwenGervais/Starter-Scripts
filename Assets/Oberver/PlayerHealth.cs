using System;
using UnityEngine;

namespace Patterns.Behavioral.Observer
{
    public class PlayerHealth : MonoBehaviour
    {
        public event Action<int, int> OnHealthChanged;

        [SerializeField] private int _maxHealth = 100;
        private int _currentHealth;

        private void Awake()
        {
            _currentHealth = _maxHealth;

            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        }

        public void TakeDamage(int damage)
        {
            _currentHealth -= damage;
            _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);

            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        }

        public void Heal(int amount)
        {
            _currentHealth += amount;
            _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);

            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
        }
    }
}