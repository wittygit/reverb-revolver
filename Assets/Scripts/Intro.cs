using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Intro : MonoBehaviour
{
    
    void Start()
    {
        StartCoroutine(StartIntro(45f));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            StopAllCoroutines();
            StartGame();
        }
    }

    private IEnumerator StartIntro(float duration)
    {
        GameManager.Instance.StartSound(ref GameManager.Instance.dispatchIntro, GameManager.Instance.dispatchIntroEvent, this.gameObject);
        yield return new WaitForSeconds(duration);
        StartGame();
    }

    private void StartGame()
    {
        GameManager.Instance.StopSound(ref GameManager.Instance.dispatchIntro);
        SceneManager.LoadScene("Main");
    }
}
