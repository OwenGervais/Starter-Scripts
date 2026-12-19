using UnityEngine;

namespace Patterns.Behavioral.Observer
{
    public class DamageTester : MonoBehaviour
    {
        [SerializeField] private PlayerHealth _playerHealth;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                _playerHealth.TakeDamage(10);
            }

            if (Input.GetKeyDown(KeyCode.H))
            {
                _playerHealth.Heal(10);
            }
        }
    }
}