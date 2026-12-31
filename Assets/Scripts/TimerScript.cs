using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimerScript : MonoBehaviour
{
    public Text myText;
    int minutes;
    int seconds;
    public float time;
    public bool isRunning;
    public bool endgame_hint_is_being_displayed = false;
    public string hint_text;
    // Start is called before the first frame update
    void Start()
    {
        minutes = 0;
        seconds = 0;
        time = 0;
        isRunning = true;
        if (StateNameController.timeIndicator == false){
            myText.text = "Fourier Sudoku";
            myText.fontSize = 11;
            myText.alignment = TextAnchor.UpperCenter;
        }
        else{
        myText.text = "0:00";
        myText.fontSize = 20;
        myText.alignment = TextAnchor.UpperCenter;}
    }

    // Update is called once per frame
    void Update()
    {
        if (isRunning){
        time += Time.deltaTime;
        minutes = (int)time / 60;
        seconds = (int)time % 60;
         if (endgame_hint_is_being_displayed == true){
            myText.text = hint_text;
            myText.fontSize = 7;
            myText.alignment = TextAnchor.UpperLeft;
        } else if (StateNameController.timeIndicator == true){
        myText.text = minutes + ":" + seconds.ToString("00");
        myText.fontSize = 20;
        myText.alignment = TextAnchor.UpperCenter;
        } else {
            myText.text = "Fourier Sudoku";
            myText.fontSize = 11;
            myText.alignment = TextAnchor.UpperCenter;
        }

        }
    }

    public void stopTimer(){
        isRunning = false;
    }

    public void startTimer(){
        isRunning = true;
    }

    public void resetTimer(){
        time = 0;
        minutes = 0;
        seconds = 0;
        myText.text = "0:00";
    }
}
