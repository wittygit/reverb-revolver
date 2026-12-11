using UnityEngine;
using UnityEngine.SceneManagement;

public class Outro : MonoBehaviour
{
    private bool canRestart = false;
    private float restartDelay = 3f;
    private float restartCounter = 0f;


    void Start()
    {
        GameManager.Instance.Score = 0;
        canRestart = false;
        StartOutro();
    }

    private void Update()
    {
        if (!canRestart)
        {
            restartCounter += Time.deltaTime;
            if (restartCounter >= restartDelay)
            {
                canRestart = true;
            }
        }
        else if (canRestart)
        { 
            if (Input.GetKeyDown(KeyCode.Mouse0)) RestartGame();
        }

    }

    private void StartOutro()
    {
        GameManager.Instance.StartSound(ref GameManager.Instance.dispatchOutro, GameManager.Instance.dispatchOutroEvent, this.gameObject);
    }

    private void RestartGame()
    {
        GameManager.Instance.StopSound(ref GameManager.Instance.dispatchOutro);
        SceneManager.LoadScene("Main");
    }
}
