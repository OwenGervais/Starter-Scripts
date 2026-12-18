using UnityEngine;

namespace Patterns.Creational.Singleton
{
    public class ScoreManager : Singleton<ScoreManager>
    {
        public void UpdateScore(int points)
        {
            Debug.Log($"Score updated by {points} points");
        }
    }

    // From another script:
    // ScoreManager.Instance.UpdateScore(100);
}