using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite sprite_blank;
    public Sprite sprite_blank_pressed;
    public Sprite sprite_one;
    public Sprite sprite_one_pressed;
    public Sprite sprite_zero;
    public Sprite sprite_zero_pressed;
    public GridConsScript gridConsScript;
    public TutorialGridScript tutGridScript;
    public GameObject highlightPrefab;
    GameObject highlightObject;
    public int x;
    public int y;
    public int value;
    public bool isSeed = false;
    public bool isTutorial = false;
    public TimerScript timerScript;

    void shiftValue(){
        if (value == -1){
            setValue(0);
        }
        else if (value == 1){
            setValue(-1);
        }
        else if (value == 0){
            setValue(1);
        }
    } 

    void pressSprite(){
        if (value == 0){
            spriteRenderer.sprite = sprite_zero_pressed;
        }
        else if (value == 1){
            spriteRenderer.sprite = sprite_one_pressed;
        }
        else{
            spriteRenderer.sprite = sprite_blank_pressed;
        }
    }

    void unpressSprite(){
        if (value == 0){
            spriteRenderer.sprite = sprite_zero;
        }
        else if (value == 1){
            spriteRenderer.sprite = sprite_one;
        }
        else{
            spriteRenderer.sprite = sprite_blank;
        }
    }

    public void setValue(int val){
        if (val == 0){
            spriteRenderer.sprite = sprite_zero;
            value = 0;
        }
        else if (val == 1){
            spriteRenderer.sprite = sprite_one;
            value = 1;
        }
        else{
            spriteRenderer.sprite = sprite_blank;
            value = -1;
        }
    }

    public void turnOnHighlight(){
        highlightObject = Instantiate(highlightPrefab, new Vector3(transform.position.x, transform.position.y, -1), Quaternion.identity, this.transform);
        highlightObject.GetComponent<HighlightScript>().OnEnable();
        //float net_scale = tutGridScript.net_scale;
        //Vector3 originalScale = highlightObject.transform.localScale;
        //highlightObject.transform.localScale = new Vector3(originalScale.x * net_scale, originalScale.y * net_scale, originalScale.z);
    }

    public void turnOffHighlight(){
        Destroy(highlightObject);
    }

    public void blink(float time){
        if (highlightObject != null){
            Destroy(highlightObject);
        }
        highlightObject = Instantiate(highlightPrefab, new Vector3(transform.position.x, transform.position.y, -1), Quaternion.identity, this.transform);
        highlightObject.GetComponent<HighlightScript>().time = time;
        highlightObject.GetComponent<HighlightScript>().OnEnable();
        StartCoroutine(destroyHighlight(time));
    }

    public IEnumerator destroyHighlight(float time){
        yield return new WaitForSeconds(time);
        Destroy(highlightObject);
    }


    void OnMouseDown(){
        pressSprite();
    }

    void OnMouseUp(){
        unpressSprite();
    }

    void OnMouseUpAsButton(){
        unpressSprite();
        if (isSeed){
            return;
        }
                    
        if (isTutorial){
            shiftValue();
            tutGridScript.setButtonValue(x, y, value);
            return;
        }

        if (timerScript.isRunning){
            shiftValue();
            gridConsScript.setButtonValue(x, y, value);
        }
        
    }

    // Start is called before the first frame update
    void Start(){
        
    }

    // Update is called once per frame
    void Update(){
        
    }
}
