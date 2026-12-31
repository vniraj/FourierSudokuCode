using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackScript : MonoBehaviour
{
    // Start is called before the first frame update
    public SpriteRenderer spriteRenderer;
    public Sprite sprite_back;
    public Sprite sprite_back_pressed;
    void OnMouseDown(){
        pressSprite();
    }

    void OnMouseUp(){
        unpressSprite();
    }

    void OnMouseUpAsButton(){
        unpressSprite();
        if (StateNameController.LoadDailyPuzzle){
            SceneManager.LoadScene("Secondary Menu Scene");
        }
        else{
            SceneManager.LoadScene("Difficulty Scene");
        }
    }
    void pressSprite(){
        spriteRenderer.sprite = sprite_back_pressed;
    }

    void unpressSprite(){
        spriteRenderer.sprite = sprite_back;
    }
}
