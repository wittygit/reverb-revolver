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

    public FMOD.Studio.EventInstance dispatchIntro;
    public FMOD.Studio.EventInstance dispatchWarning;
    public FMOD.Studio.EventInstance dispatchOutro;


    public FMODUnity.EventReference gunShotEvent;
    public FMODUnity.EventReference gunImpactEvent;
    public FMODUnity.EventReference gunNearMissEvent;

    public FMODUnity.EventReference playerBreathLoopEvent;
    public FMODUnity.EventReference playerDeathEvent;

    public FMODUnity.EventReference zombieLoopEvent;

    public FMODUnity.EventReference windLoopEvent;

    public FMODUnity.EventReference musicLoopEvent;

    public FMODUnity.EventReference dispatchIntroEvent;
    public FMODUnity.EventReference dispatchWarningEvent;
    public FMODUnity.EventReference dispatchOutroEvent;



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

    public void StartSound(ref FMOD.Studio.EventInstance eventInstance, FMODUnity.EventReference eventReference, GameObject obj)
    {
        eventInstance = FMODUnity.RuntimeManager.CreateInstance(eventReference);
        eventInstance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(obj));
        eventInstance.start();
    }

    public void StopSound(ref FMOD.Studio.EventInstance eventInstance)
    {
        eventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        eventInstance.release();
    }
    
    public void PlayOneShot(ref FMOD.Studio.EventInstance eventInstance, FMODUnity.EventReference eventReference, GameObject obj)
    {
        eventInstance = FMODUnity.RuntimeManager.CreateInstance(eventReference);
        eventInstance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(obj));
        eventInstance.start();
        eventInstance.release();
    }

    public void StartNon3DSound(ref FMOD.Studio.EventInstance eventInstance, FMODUnity.EventReference eventReference)
    {
        eventInstance = FMODUnity.RuntimeManager.CreateInstance(eventReference);
        eventInstance.start();
    }
}
