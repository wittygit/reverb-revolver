using FMOD.Studio;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Score = 0;
    public float EnemySpeed = 2f;

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float speedIncrementRate = 0.25f;

    [Header("FMOD")]
    public FMOD.Studio.EventInstance gunShot;
    public FMOD.Studio.EventInstance gunImpact;
    public FMOD.Studio.EventInstance gunNearMiss;

    public FMOD.Studio.EventInstance playerBreathLoop;
    public FMOD.Studio.EventInstance playerDeath;

    public FMOD.Studio.EventInstance zombieLoop;

    public FMOD.Studio.EventInstance windLoop;

    public FMOD.Studio.EventInstance musicLoop;


    public FMODUnity.EventReference gunShotEvent;
    public FMODUnity.EventReference gunImpactEvent;
    public FMODUnity.EventReference gunNearMissEvent;

    public FMODUnity.EventReference playerBreathLoopEvent;
    public FMODUnity.EventReference playerDeathEvent;

    public FMODUnity.EventReference zombieLoopEvent;

    public FMODUnity.EventReference windLoopEvent;

    public FMODUnity.EventReference musicLoopEvent;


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

    public void StartSound(FMOD.Studio.EventInstance eventInstance, FMODUnity.EventReference eventReference)
    {
        eventInstance = FMODUnity.RuntimeManager.CreateInstance(eventReference);
        eventInstance.start();
    }

    public void StopSound(FMOD.Studio.EventInstance eventInstance)
    {
        eventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        eventInstance.release();
    }
    
    public void PlayOneShot(FMOD.Studio.EventInstance eventInstance, FMODUnity.EventReference eventReference)
    {
        eventInstance = FMODUnity.RuntimeManager.CreateInstance(eventReference);
        eventInstance.start();
        eventInstance.release();
    }

    public void SetFMODPosition(FMOD.Studio.EventInstance eventInstance, GameObject gameObject)
    {
        eventInstance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(gameObject));
    }

}
