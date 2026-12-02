using System;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class WS4 : MonoBehaviour
{
    //Instans för audioManager;
    public static WS4 Instance;
    
    //Dictionery är som en array fast med två nycklar som går till två olika ställen.
    Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>();
    
    private VCA vcaVariable;

    public EventReference eventRef;
    private EventInstance eventInstans;
    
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
    //man kan komma åt det i en annan script, WS4.Instance();
    private void Start()
    {
        //Kopiera pathen i Fmod på vca:n.
        vcaVariable = RuntimeManager.GetVCA("vcaCopyPath");
        //lägger till en nyckel.
        vcaDictionary.Add("Master", vcaVariable);
        
        eventInstans = RuntimeManager.CreateInstance(eventRef);
        eventInstans.getDescription(out EventDescription eventDescription);
        
        eventDescription.getPath(out string path);
    }

    public void MyPublicFunc()
    {
        if (vcaDictionary.ContainsKey("Master"))
        {
            vcaDictionary["Master"].setVolume(1);
            vcaDictionary["Master"].getVolume(out float volume);
            //Tar bort nyckeln till vca:n.
            vcaDictionary.Remove("Master");
        }
    }
}
