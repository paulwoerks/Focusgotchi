using UnityEngine;
using System.Collections;
using UnityEngine.UI;


namespace MagicIconCreator
{

    public class LoadingScreen : MonoBehaviour
    {
        public string loadingText = "Loading";

        IEnumerator coLoad;
        Text text;
        Canvas canvas;

        public void StartLoading()
        {
            canvas.enabled = true;
            coLoad = CoUpdateLoading();
            StartCoroutine(coLoad);
        }

        public void StopLoading()
        {
            if (coLoad != null) StopCoroutine(coLoad);
            coLoad = null;
            canvas.enabled = false;
        }


        IEnumerator CoUpdateLoading()
        {
            int count = 0;
            string txt = loadingText;

            while (true)
            {
                yield return new WaitForSeconds(0.2f);
                txt += ".";
                if (count > 3)
                {
                    txt = loadingText;
                    count = 0;
                }

                count++;
                text.text = txt;
            }
        }


        void Awake()
        {
            canvas = GetComponentInChildren<Canvas>();
            text = GetComponentInChildren<Text>();
        }


    }
}