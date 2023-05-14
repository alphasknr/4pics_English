using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Screenfit : MonoBehaviour
{
    public Camera maincam;
    public float balcam;
    private void Start()
    {
        maincam.orthographicSize = balcam * Screen.height / Screen.width;
    }


#if UNITY_EDITOR
    private void Update()
    {
        if (Application.isEditor) {
            maincam.orthographicSize = balcam * Screen.height / Screen.width;
           // Debug.Log("this is for unity editor");
        }
    }
#endif

}
