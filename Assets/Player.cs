using UnityEngine;

public class Player : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Patterns.Creational.Singleton.ScoreManager.Instance.UpdateScore(100);
        }
    }
}
