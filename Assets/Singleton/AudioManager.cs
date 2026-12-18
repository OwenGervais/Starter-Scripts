using UnityEngine;

namespace Patterns.Creational.Singleton
{
    public class AudioManager : Singleton<AudioManager>
    {
        public void PlaySound(string name)
        {
            Debug.Log($"{name} running");
        }
    }

    // From another script:
    // AudioManager.Instance.PlaySound("Jump");
}