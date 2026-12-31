using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class VictoryScript : MonoBehaviour
{
    public TMP_Text myText;
    public FadeScript fadeScript;
    float timeStayed;

    void Start(){
        fadeScript.SetAlpha1();
        fadeScript.StartFadeOut(0.1f);
        timeStayed = 0;
        int total_seconds = (int)StateNameController.millisecondsTaken/1000;
        int seconds = (int)total_seconds%60;
        int minutes = (int)total_seconds/60;

        myText.text = "Well done!\n\nTime taken:\n" + minutes.ToString() + ":" + seconds.ToString("00");
    }

    void Update(){
        timeStayed += Time.deltaTime;
        if (timeStayed > 2){
            StateNameController.millisecondsTaken = 0;
            fadeScript.SetAlpha0();
            fadeScript.StartFadeIn(0.1f, "Secondary Menu Scene");
            //UnityEngine.SceneManagement.SceneManager.LoadScene("Secondary Menu Scene");
        }
    }
}
