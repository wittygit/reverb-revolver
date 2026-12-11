using UnityEngine;

public class StartGame : MonoBehaviour
{
    void Start()
    {
        GameManager.Instance.StartNon3DSound(ref GameManager.Instance.windLoop, GameManager.Instance.windLoopEvent);
        GameManager.Instance.StartCoroutine(GameManager.Instance.SpawnEnemy(0f, new Vector3(0, 1, 20)));
    }


}
