using UnityEngine;
using System.Collections;


namespace TMPro.Examples
{

    public class TeleType : MonoBehaviour
    {
        private string[] lines;
        public TextAsset mfile;
        int i = 0;
        public TMP_Text note;


        void Awake()
        {
            PlayerPrefs.GetInt("facts");
        }

        IEnumerator Start()
        {
            lines = mfile.text.Split('\n');
            i = PlayerPrefs.GetInt("facts");
            Debug.Log(i);

            while (i < 5)
            {
                note.text = lines[i];
                yield return new WaitForSeconds(2.0f);
                note.text = lines[i];
                Debug.Log(lines[i]);
                if (i == 5) { i = 0; }
                i++;
                PlayerPrefs.SetInt("facts", i);
            }
        }
    }
}