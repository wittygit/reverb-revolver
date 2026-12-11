using System;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Vector3 SpawnPosition;
    [SerializeField] private Vector3[] possibleSpawnPositions;
    [SerializeField] private float spawnDelay = 2f;

    private GameObject player;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        transform.position = SpawnPosition;
        GameManager.Instance.SetFMODPosition(GameManager.Instance.zombieLoop, this.gameObject);
        GameManager.Instance.StartSound(GameManager.Instance.zombieLoop, GameManager.Instance.zombieLoopEvent);
    }

    void Update()
    {
        if(player != null)
        {
            Vector3 playerPosition = player.transform.position;
            transform.position = Vector3.MoveTowards(transform.position, playerPosition, GameManager.Instance.EnemySpeed * Time.deltaTime);
        }

        GameManager.Instance.SetFMODPosition(GameManager.Instance.zombieLoop, this.gameObject);
    }

    public void Die()
    {
        GameManager.Instance.StopSound(GameManager.Instance.zombieLoop);
        GameManager.Instance.SetFMODPosition(GameManager.Instance.gunImpact, gameObject);
        GameManager.Instance.PlayOneShot(GameManager.Instance.gunImpact, GameManager.Instance.gunImpactEvent);
        // play death sound
        GameManager.Instance.AddScore();
        Vector3 newSpawnPosition = possibleSpawnPositions[UnityEngine.Random.Range(0, possibleSpawnPositions.Length-1)];
        while (newSpawnPosition == SpawnPosition)
        {
            newSpawnPosition = possibleSpawnPositions[UnityEngine.Random.Range(0, possibleSpawnPositions.Length - 1)];
        }
        if (newSpawnPosition != SpawnPosition)
        {
            GameManager.Instance.StartCoroutine(GameManager.Instance.SpawnEnemy(spawnDelay, newSpawnPosition));
        }
        Destroy(gameObject);
    }
}
