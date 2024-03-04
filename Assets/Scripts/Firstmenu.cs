using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Firstmenu : MonoBehaviour
{
    
    public void Quiting()
    {
        Application.Quit();
    }

    public void Moreon()
    {
        Application.OpenURL("https://play.google.com/store/apps/developer?id=Alpha+Apps+%26+Games");
    }

    public void Reset()
    {
        PlayerPrefs.SetInt("ads", 1);
    }
    public void Facebook()
    {
        Application.OpenURL("https://www.facebook.com/alphasmart.online");
    }
    public void Twitter()
    {
        Application.OpenURL("https://twitter.com/AlphaSmart5");
    }
    public void Internet()
    {
        Application.OpenURL("https://www.alphasols.in.net");
    }
    public void Youtube()
    {
        Application.OpenURL("https://www.youtube.com/channel/UCrfd9ArUbYQWxwSCJVFqb6Q");
    }
    public void Privacypolicy()
    {
        Application.OpenURL("https://sites.google.com/view/alpha-apps-games-privacypolicy/home");
    }
    public void Rating()
    {
        Application.OpenURL("https://sites.google.com/view/alpha-apps-games-privacypolicy/home");
    }
  
}
