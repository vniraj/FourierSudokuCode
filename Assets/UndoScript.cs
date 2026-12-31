using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UndoScript : MonoBehaviour
{
    public GridConsScript gridConsScript;
    public SpriteRenderer spriteRenderer;
    public Sprite sprite_undo;
    public Sprite sprite_undo_pressed;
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
        gridConsScript.undo();
    }

    void pressSprite(){
        spriteRenderer.sprite = sprite_undo_pressed;
    }

    void unpressSprite(){
        spriteRenderer.sprite = sprite_undo;
    }

}
