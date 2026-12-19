using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace Patterns.Behavioral.Observer
{
    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private PlayerHealth _playerHealth;
        [SerializeField] EventReference hurt = default;
        [SerializeField] EventReference heal = default;

        private float _lastHealthRatio = 1f;

        private void OnEnable()
        {
            _playerHealth.OnHealthChanged += PlayHitSound;
        }

        private void OnDisable()
        {
            _playerHealth.OnHealthChanged -= PlayHitSound;
        }

        private void PlayHitSound(int currentHealth, int maxHealth)
        {
            float healthRatio = (float)currentHealth / maxHealth;
            MakeSound(healthRatio);
        }

        private void MakeSound(float healthRatio)
        {
            
            EventInstance audioEvent;
            if (_lastHealthRatio < healthRatio)
            {
                //Play heal sound.
                audioEvent = RuntimeManager.CreateInstance(heal);
            }
            else if (_lastHealthRatio > healthRatio)
            {
                //Play hurt sound.
                audioEvent = RuntimeManager.CreateInstance(hurt);
            }
            else
            {
                //No change in health ratio, no sound to play.
                return;
            }

            audioEvent.set3DAttributes(RuntimeUtils.To3DAttributes(this.gameObject));
            audioEvent.start();
            audioEvent.release();

            Debug.Log("Health ratio changed from " + _lastHealthRatio + " to " + healthRatio);

            //Tecnically a dirty flag too right?
            _lastHealthRatio = healthRatio;

        }
    }
}