using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    //Utmaning ladda olika banks beroende på level.
    [SerializeField] EventReference eventRef;

    public string level1Bank;
    public string level2Bank;

    public static AudioManager Instance;
    
    EventInstance  eventInstance;
    
    private bool isPlaying = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
    
    void Start()
    {
        eventInstance = RuntimeManager.CreateInstance(eventRef);
    }
    
    //Loada olika banks metod kanske...
    public void LoadLevel1Bank()
    {
        RuntimeManager.LoadBank(level1Bank, loadSamples:true);
    }
    //Switchar banken, kan utvecklas.
    public void LoadLevel2Bank()
    {
        RuntimeManager.UnloadBank(level1Bank);
        RuntimeManager.LoadBank(level2Bank, loadSamples:true);
    }
    
    //Spelar musiken.
    public void playMusic()
    {
        if (isPlaying != true)
        {
            eventInstance.start();
            isPlaying = true;
        }
    }
    
    //Stoppar musiken.
    public void stopMusic()
    {
        if (isPlaying != false)
        {
            eventInstance.stop(STOP_MODE.IMMEDIATE);
            isPlaying = false;
        }
    }

    public void MusicParamaterChange(float value)
    {
        if (isPlaying != false)
        {
            eventInstance.setParameterByName("ExampleParam", value);
        }
    }
}
