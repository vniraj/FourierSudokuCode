using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialScript : MonoBehaviour
{
    public FadeScript fadeScript;
    // Start is called before the first frame update
    void Start()
    {
        fadeScript.SetAlpha1();
        fadeScript.StartFadeOut(0.05f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)){
            BackButton();
        }
    }

    public void BackButton(){
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.05f, "Main Menu Scene");
    }
}
