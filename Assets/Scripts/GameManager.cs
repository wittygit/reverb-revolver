using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score = 0;
    public float EnemySpeed = 2f;

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float speedIncrementRate = 0.25f;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        StartCoroutine(SpawnEnemy(0f, new Vector3(0, 1, 20)));
    }

    void Update()
    {
        
    }

    public IEnumerator SpawnEnemy(float duration, Vector3 pos)
    {
        yield return new WaitForSeconds(duration);
        GameObject newEnemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
        newEnemy.GetComponent<Enemy>().SpawnPosition = pos;
    }

    public void AddScore()
    {
        Score++;
        EnemySpeed += speedIncrementRate;
    }

}
