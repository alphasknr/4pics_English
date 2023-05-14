using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Backbtns : MonoBehaviour
{
    public Button bm, bc, bsa, bo, be;
    int b = 0, c = 0, a = 0;

    public void Bchange(int bc)
    {
        b = bc;
        PlayerPrefs.SetInt("backbn", b);
    }
    public void Cchange(int cc)
    {
        c = cc;
    }
    public void Achange(int ac)
    {
        a = ac;
    }

    private void Start()
    {
        b = PlayerPrefs.GetInt("backbn", 0);
        c = 0;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            b = PlayerPrefs.GetInt("backbn", 0);
          //  Debug.Log("a" +a+"b"+b+"c"+c);
            if(a == 0)
            {
                b = PlayerPrefs.GetInt("backbn", 0);
                if (b == 0) { }//Application.Quit(); }
                else if (b == 1) { bm.onClick.Invoke(); b = 0; }
                else if (b == 2) { bc.onClick.Invoke(); b = 1; }
              
                PlayerPrefs.SetInt("backbn", b);
            }
            else if (a == 1) { bsa.onClick.Invoke(); a = 0; b = 1; }
            else if (a == 2) { bsa.onClick.Invoke(); a = 0; b = 0; }
           
        }
    }
}

