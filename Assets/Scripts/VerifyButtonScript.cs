using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VerifyButtonScript : MonoBehaviour
{
    public GridConsScript gridConsScript;
    public SpriteRenderer spriteRenderer;
    public Sprite sprite_verify;
    public Sprite sprite_verify_pressed;

    void OnMouseDown(){
        pressSprite();
    }

    void OnMouseUp(){
        unpressSprite();
    }

    void OnMouseUpAsButton(){
        unpressSprite();
        gridConsScript.ForceCheckPeriodColours();
    }

    void pressSprite(){
        spriteRenderer.sprite = sprite_verify_pressed;
    }

    void unpressSprite(){
        spriteRenderer.sprite = sprite_verify;
    }
}
