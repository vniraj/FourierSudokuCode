using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class SecondaryMenuScript : MonoBehaviour
{
    // Start is called before the first frame update
    public FadeScript fadeScript;
    public TMP_Text TitleText;
    public Sprite button_unchecked;
    public Sprite button_unchecked_pressed;
    public Sprite button_checked;
    public Sprite button_checked_pressed;
    
    public GameObject button4;
    public GameObject button6;
    public GameObject button8;
    public void Start()
    {
        fadeScript.SetAlpha1();
        fadeScript.StartFadeOut(0.1f);
        if(StateNameController.LoadDailyPuzzle){
            string day = System.DateTime.Now.DayOfWeek.ToString();//StateNameController.isPlayGamesConnected.ToString();
            TitleText.text = day;
            TitleText.fontSize = 25;
        }
        else{
            TitleText.text = "Choose\ndimension";
            TitleText.fontSize = 20;
        }
        int date = System.DateTime.Now.Day;
        if (date != StateNameController.date_of_last_puzzle){
            StateNameController.is4Solved = false;
            StateNameController.is6Solved = false;
            StateNameController.is8Solved = false;
            StateNameController.date_of_last_puzzle = date;
            StateNameController.month_of_last_puzzle = System.DateTime.Now.Month;
            StateNameController.year_of_last_puzzle = System.DateTime.Now.Year;
        }

        SpriteState spriteState_checked = new SpriteState();
        spriteState_checked.pressedSprite = button_checked_pressed;
        spriteState_checked.highlightedSprite = button_checked;
        spriteState_checked.disabledSprite = button_checked;

        SpriteState spriteState_unchecked = new SpriteState();
        spriteState_unchecked.pressedSprite = button_unchecked_pressed;
        spriteState_unchecked.highlightedSprite = button_unchecked;
        spriteState_unchecked.disabledSprite = button_unchecked;
        if (StateNameController.is4Solved && StateNameController.LoadDailyPuzzle){
            button4.GetComponent<Image>().sprite = button_checked;
            button4.GetComponent<Button>().spriteState = spriteState_checked;
        }
        else{
            button4.GetComponent<Image>().sprite = button_unchecked;
            button4.GetComponent<Button>().spriteState = spriteState_unchecked;
            
        }
        if (StateNameController.is6Solved && StateNameController.LoadDailyPuzzle){
            button6.GetComponent<Image>().sprite = button_checked;
            button6.GetComponent<Button>().spriteState = spriteState_checked;
            
        }
        else{
            button6.GetComponent<Image>().sprite = button_unchecked;
            button6.GetComponent<Button>().spriteState = spriteState_unchecked;
            
        }
        if (StateNameController.is8Solved && StateNameController.LoadDailyPuzzle){
            button8.GetComponent<Image>().sprite = button_checked;
            button8.GetComponent<Button>().spriteState = spriteState_checked;
            
        }
        else{
            button8.GetComponent<Image>().sprite = button_unchecked;
            button8.GetComponent<Button>().spriteState = spriteState_unchecked;
            
        }
        
    }
    public void Load4DifficultyScreen(){
        StateNameController.dimension = 4;
        fadeScript.SetAlpha0();
        if (StateNameController.LoadDailyPuzzle){
            fadeScript.StartFadeIn(0.05f, "Puzzle Scene");
        }else{
            fadeScript.StartFadeIn(0.05f, "Difficulty Scene");
        }    
    }

    public void Load6DifficultyScreen(){
        StateNameController.dimension = 6;
        fadeScript.SetAlpha0();
        if (StateNameController.LoadDailyPuzzle){
            fadeScript.StartFadeIn(0.05f, "Puzzle Scene");
        }else{
            fadeScript.StartFadeIn(0.05f, "Difficulty Scene");
        }
    }

    public void Load8DifficultyScreen(){
        StateNameController.dimension = 8;
        fadeScript.SetAlpha0();
        if (StateNameController.LoadDailyPuzzle){
            fadeScript.StartFadeIn(0.05f, "Puzzle Scene");
        }else{
            fadeScript.StartFadeIn(0.05f, "Difficulty Scene");
        }
    }

    public void BackButton(){
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.05f, "Main Menu Scene");
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)){
            BackButton();
        }
    }
}
