using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CheckMovie : MonoBehaviour
{
    

    public Sprite[] movie;
    public Image mainia;
    public Button one, cbtn;
    public ParticleSystem ps1, ps2;
    public TMP_Text ltext, ctext, wtext, xtext, coinstext, htext;
    public Text thename, btext;
    public InputField input;
    public GameObject bgpic, wrongp, bwin;
    public Animator picm, win, clue, shop, pset, koins, twin;
    public Color r1;
    public ScrollRect sshop;
    int n = 0, l = 1, p = 0, s = 0, c, h, level, hp = 0, al;
    string[] st, cl;
    public TextAsset clist;


    private void Awake()
    {
        wrongp.SetActive(false);
        bgpic.SetActive(true);
        bwin.SetActive(false);
        PlayerPrefs.GetInt("lvl");
        PlayerPrefs.GetInt("coins");
        PlayerPrefs.GetInt("hints");
    }
    private void Start()
    {
        level = PlayerPrefs.GetInt("lvl");
        c = PlayerPrefs.GetInt("coins");
        h = PlayerPrefs.GetInt("hints");
        mainia.sprite = movie[level];
        ltext.text = (level + 1).ToString();
        coinstext.text = c.ToString();
        htext.text = h.ToString();
        n = level;
        l = n + 1;
        Setclue();
        Btn1();
    }
    public void Keyopen()
    {
        // Debug.Log("keyboard");
    }

    private void Update()
    {
        if (l >= 100) { ps1.Play(); ps2.Play(); twin.Play("totalwin"); }
    }

    public void Checking()
    {
        //Debug.Log(movie[n].name);
        //Debug.Log(thename.text.ToLower());
        if (thename.text.ToLower() == movie[n].name)
        {

            wtext.text = "'" + movie[n].name + "' is the correct answer";
            wtext.color = r1;
            picm.Play("nextlevel");
            StartCoroutine(Midlevel());
            p = 1;
            bwin.SetActive(true);
            win.Play("wins1");
            koins.Play("coins");
            n += 1;
            l += 1;
            PlayerPrefs.SetInt("lvl", n);
            PlayerPrefs.SetInt("coins", c);
            StartCoroutine(Kains(2));
            h = 0;
            //Debug.Log("hie");
        }
        else
        {
            xtext.color = Color.red;
            xtext.text = "'" + input.text + "' is the wrong answer";
            wrongp.SetActive(true);
            StartCoroutine(Wrongobj());
        }
        Btn1();
    }

    public void Hintsbuy(int hi)
    {
        if(hi == 1) { h += 10; htext.text = h.ToString(); }
        else if(hi == 2) { h += 1; htext.text = h.ToString(); }
        PlayerPrefs.SetInt("hints", h);
        //Debug.Log(h);
    }
    public void Boughtcoins(int ci)
    {
        if(ci == 1) { StartCoroutine(Kains(1)); }
        else if(ci == 2) { StartCoroutine(Kains(2)); }
        else if(ci == 3) { c -= 1000; coinstext.text = c.ToString(); Hintsbuy(2); }
        PlayerPrefs.SetInt("coins", c);
    }
    public IEnumerator Kains(int cb)
    {
        yield return new WaitForSeconds(1f);
        if(cb == 1) { c += 1500; coinstext.text = c.ToString(); }
        else if(cb == 2) { c += 100; coinstext.text = c.ToString(); }
        PlayerPrefs.SetInt("coins", c);
        Btn1();
    }
    public void Scrshop()
    {
        sshop.verticalNormalizedPosition = 0f;
    }
    public void Scrshop1()
    {
        sshop.verticalNormalizedPosition = 1.0f;
        
    }
    public void Panels()
    {
        if (p == 1)
        {
            StartCoroutine(Newlevel());
            win.Play("wins2");
            bwin.SetActive(false);
            // Debug.Log("hiey");
        }
        else if (p == 2)
        {
            bwin.SetActive(false);
            clue.Play("clue2");
        }
        else if (p == 3)
        {
            bwin.SetActive(false);
            shop.Play("shop2");
        }

    }

    public void Btn1()
    {
        if (c >= 1000) { one.interactable = true; }
        else { one.interactable = false; }
    }

    public void Setclue()
    {
        st = movie[n].name.Split(' ');
        cl = clist.text.Split('\n');
        al = st.Length;
    }

    public void Clue()
    {
       // Debug.Log(al);
        if (h > 0)
        {
            hp += 1;
            if (al < 1) { h += 1; }
            if (al == 1)
            {
                ctext.text = ctext.text + "\n<align=center><color=red><size=80%> CLUES OVER ";
                h += 1;
                al -= 1;
            }
           
            if (hp == 1)
            {
                ctext.text = "<color=black><size=80%> Main Clue : <color=blue><size=100%> " + cl[n].ToUpper(); 
            }
            else if (hp == 2 & al > 1)
            {
                ctext.text = ctext.text + "\n<color=black><size=80%> 1st Word : <color=blue><size=100%> " + st[0].ToUpper();
                al -= 1;
            }
            else if (hp == 3 & al > 1)
            {
                ctext.text = ctext.text + "\n<color=black><size=80%> 2nd Word : <color=blue><size=100%> " + st[1].ToUpper();
                al -= 1;
            }
            else if (hp == 4 & al > 1)
            {
                ctext.text = ctext.text + "\n<color=black><size=80%> 3rd Word : <color=blue><size=100%> " + st[2].ToUpper();
                al -= 1;
            }
            else if (hp == 5 & al > 1)
            {
                ctext.text = ctext.text + "\n<color=black><size=80%> 4th Word : <color=blue><size=100%> " + st[3].ToUpper();
                al -= 1;
            }

            FindObjectOfType<Backbtns>().Bchange(2);
            bwin.SetActive(true);
            clue.Play("clue1");
            h -= 1;
            htext.text = h.ToString();
            PlayerPrefs.SetInt("hints", h);
            p = 2;
        }
        else if (h <= 0)
        {
            shop.Play("shop1");
            FindObjectOfType<Purchaser>().Showprice();
            FindObjectOfType<Backbtns>().Achange(1);
        }
      

    }
    IEnumerator Midlevel()
    {
        yield return new WaitForSeconds(1f);
        picm.enabled = false;
    }

    IEnumerator Newlevel()
    {
        picm.enabled = true;
        input.text = "";
        ltext.text = l.ToString();
        mainia.sprite = movie[n];
        Setclue();
        yield return new WaitForEndOfFrame();

    }

    IEnumerator Wrongobj()
    {
        yield return new WaitForSeconds(1);
        wrongp.SetActive(false);
    }

    public void Retry()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(0);
        // Debug.Log("Reloading......");
    }

    public void Shopp()
    {
        shop.Play("shop1");
        p = 3;
    }

    public void More()
    {
        Application.OpenURL("https://play.google.com/store/apps/developer?id=Alpha+Apps+%26+Games");
    }
    public void Aboutus()
    {
        Application.OpenURL("https://www.alphasmart.online");
    }
    public void Rateus()
    {
        Application.OpenURL("https://play.google.com/store/apps/details?id=com.englishsong.fourpics");
    }
    public void Privacy()
    {
        Application.OpenURL("https://sites.google.com/view/alpha-apps-games-privacypolicy/home");
    }
    public void Facebook()
    {
        Application.OpenURL("https://www.facebook.com/alphasmart.online");
    }
    public void Twitter()
    {
        Application.OpenURL("https://twitter.com/AlphaSmart5");
    }
    public void Youtube()
    {
        Application.OpenURL("https://www.youtube.com/channel/UCrfd9ArUbYQWxwSCJVFqb6Q");
    }
    public void Website()
    {
        Application.OpenURL("https://linktr.ee/Alpha_Apps_and_Games");
    }
    public void Exitapp()
    {
        Application.Quit();
    }

    public void Optset()
    {
        if(s == 1) { pset.Play("set2"); s = 0; } 
        else { pset.Play("set1"); s = 1; }
    }
   
}
