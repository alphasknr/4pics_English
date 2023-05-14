using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loads : MonoBehaviour
{

    private void Start()
    {
        StartCoroutine(Loadin());
    }


    IEnumerator Loadin()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(1);
    }


}
