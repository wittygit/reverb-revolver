using FMOD.Studio;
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
        GameManager.Instance.StartSound(ref GameManager.Instance.zombieLoop, GameManager.Instance.zombieLoopEvent, this.gameObject);
    }

    void Update()
    {
        if(player != null)
        {
            Vector3 playerPosition = player.transform.position;
            transform.position = Vector3.MoveTowards(transform.position, playerPosition, GameManager.Instance.EnemySpeed * Time.deltaTime);
        }

        GameManager.Instance.zombieLoop.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(gameObject));
    }

    public void Die()
    {
        GameManager.Instance.StopSound(ref GameManager.Instance.zombieLoop);
        GameManager.Instance.gunImpact.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(gameObject));
        GameManager.Instance.PlayOneShot(ref GameManager.Instance.gunImpact, GameManager.Instance.gunImpactEvent, this.gameObject);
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
