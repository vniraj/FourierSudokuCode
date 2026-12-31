using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsScript : MonoBehaviour
{
    public FadeScript fadeScript;
    public Toggle periodValidityToggle;
    public Toggle timeIndicatorToggle;

    // Start is called before the first frame update
    void Start()
    {
        periodValidityToggle.isOn = StateNameController.periodValidityIndicator;
        timeIndicatorToggle.isOn = StateNameController.timeIndicator;
        fadeScript.SetAlpha1();
        fadeScript.StartFadeOut(0.05f);
    }

    public void TogglePeriodValidity(bool turned_on){
        StateNameController.periodValidityIndicator = turned_on;
    }

    public void ToggleTimeIndicator(bool turned_on){
        StateNameController.timeIndicator = turned_on;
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
