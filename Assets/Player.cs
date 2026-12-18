using UnityEngine;

public class Player : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space key was pressed.");
            Patterns.Creational.Singleton.AudioManager.Instance.PlaySound("Jump");
            Patterns.Creational.Singleton.ScoreManager.Instance.UpdateScore(100);
        }
    }
}
