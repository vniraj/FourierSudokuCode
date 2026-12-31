using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetScript : MonoBehaviour
{
    public GridConsScript gridConsScript;
    public SpriteRenderer spriteRenderer;
    public Sprite sprite_reset;
    public Sprite sprite_reset_pressed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown(){
        pressSprite();
    }

    void OnMouseUp(){
        unpressSprite();
    }

    void OnMouseUpAsButton(){
        unpressSprite();
        gridConsScript.reset();
    }

    void pressSprite(){
        spriteRenderer.sprite = sprite_reset_pressed;
    }

    void unpressSprite(){
        spriteRenderer.sprite = sprite_reset;
    }
}
