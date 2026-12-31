using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturnToMenuScript : MonoBehaviour
{
    public FadeScript fadeScript;
    void OnMouseDown()
    {
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.1f, "Difficulty Scene");
    }
}
