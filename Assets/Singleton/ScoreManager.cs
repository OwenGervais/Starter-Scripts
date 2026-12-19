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

    //ScoreManager.Instance.UpdateScore(100);
}