using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DifficultyScript : MonoBehaviour
{
    public TMP_Text TitleText;
    public FadeScript fadeScript;
    // Start is called before the first frame update
    void Start()
    {
        int dimension = StateNameController.dimension;
        TitleText.text = dimension.ToString() + "X" + dimension.ToString();
        fadeScript.SetAlpha1();
        fadeScript.StartFadeOut(0.01f);
    }

    public void LoadEasy(){
        StateNameController.difficulty = "easy";
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.05f, "Puzzle Scene");
    }

    public void LoadMedium(){
        StateNameController.difficulty = "medium";
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.05f, "Puzzle Scene");
    }

    public void LoadHard(){
        StateNameController.difficulty = "hard";
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.05f, "Puzzle Scene");
    }

    public void Back(){
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.1f, "Secondary Menu Scene");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)){
            Back();
        }
    }
}
