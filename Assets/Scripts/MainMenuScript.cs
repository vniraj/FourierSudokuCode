using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    public FadeScript fadeScript;
    // Start is called before the first frame update
    void Start()
    {
        StateNameController.LoadDailyPuzzle = false;
        fadeScript.SetAlpha1();
        fadeScript.StartFadeOut(0.01f);
    }

    // Update is called once per frame
    //void Update()
    //{
    //}



    public void LoadSecondMenu(){
        StateNameController.LoadDailyPuzzle = false;
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.1f, "Secondary Menu Scene");
        //SceneManager.LoadScene("Secondary Menu Scene");
    }

    public void LoadDailyPuzzle(){
        StateNameController.LoadDailyPuzzle = true;
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.1f, "Secondary Menu Scene");
        //SceneManager.LoadScene("Game Scene");
    }

    public void LoadSettings(){
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.1f, "Settings Scene");
        //SceneManager.LoadScene("Settings Scene");
    }

    public void LoadTutorial(){
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.1f, "Tutorial Scene");
        //SceneManager.LoadScene("Tutorial Scene");
    }
}