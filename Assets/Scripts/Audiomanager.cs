using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Audiomanager : MonoBehaviour
{
    public Sound[] sounds;
    public static Audiomanager instance;
    [Range(0f, 1f)]
    public float v1, v2;

    int m = 0, s = 0;
    public Image msc, snd, msc1, snd1;
    public Color c1, c2;


    void Awake()
    {

        if (instance == null)
            instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);

        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
           
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
        PlayerPrefs.GetInt("sownd");
        PlayerPrefs.GetInt("moosic");

    }

    private void Start()
    {
        m = PlayerPrefs.GetInt("moosic");
        s =  PlayerPrefs.GetInt("sownd");
       
        if (m == 1) { UnMute("music"); msc.color = c1; msc1.color = c1; m = 0; }
        else if (m == 0) { Mute("music"); msc.color = c2; msc1.color = c2; m = 1; }
        if (s == 1) { UnMute("clicksound"); snd.color = c1; snd1.color = c1; s = 0;  }
        else if (s == 0) { Mute("clicksound"); snd.color = c2; snd1.color = c2; s = 1; }

       Musicplay();
    }

    public void Cmusic()
    {
        if(m == 1) { UnMute("music"); msc.color = c1; msc1.color = c1; m = 0; PlayerPrefs.SetInt("moosic", 1); }
        else { Mute("music"); msc.color = c2; msc1.color = c2; m = 1; PlayerPrefs.SetInt("moosic", 0); }
        Debug.Log("msusic");
    }

    public void Csound()
    {
        if(s == 1) { UnMute("clicksound"); snd.color = c1; snd1.color = c1; s = 0; PlayerPrefs.SetInt("sownd", 1); }
        else { Mute("clicksound"); snd.color = c2; snd1.color = c2; s = 1; PlayerPrefs.SetInt("sownd", 0); }
    }

    public void Musicplay()
    {
        Play("music");
    }

    public void Clicksound()
    {
        Play("clicksound");
    }
    
    public void Play(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);
        if(s==null)
        {
            Debug.Log("Sound:" + name + "not found on game");
            return;
        }

        s.source.Play();
    }

    public void Stop(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);

        s.source.Stop();
    }
    
    public void Mute(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);

        s.source.mute = true;
    }
    public void UnMute(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);

        s.source.mute = false;
    }



}


