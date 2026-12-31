using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IndicatorScript : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite[] sprites_gray;
    public Sprite[] sprites_green;
    public Sprite[] sprites_red;

    public GameObject highlightPrefab;
    GameObject highlightObject;
    public TutorialGridScript tutGridScript;

    int value;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void setValue(int Value){
        //defaults to gray
        if (Value > 16){
            Value = 16;
            Debug.Log("Value is greater than 16");
        }else if(Value < 1){
            Value = 1;
            Debug.Log("Value is less than 1");
        }
       spriteRenderer.sprite = sprites_gray[Value - 1];
       value = Value;
    }

    public void setValue(int Value, string color){
        if(color == "green"){
            spriteRenderer.sprite = sprites_green[Value - 1];
        }else if(color == "red"){
            spriteRenderer.sprite = sprites_red[Value - 1];
        }else{
            spriteRenderer.sprite = sprites_gray[Value - 1];
        }
        value = Value;
    }

    public void setColor(string color){
        if(color == "green"){
            spriteRenderer.sprite = sprites_green[value - 1];
        }else if(color == "red"){
            spriteRenderer.sprite = sprites_red[value - 1];
        }else{
            spriteRenderer.sprite = sprites_gray[value - 1];
        }
    }

    public void turnOnHighlight(){
        highlightObject = Instantiate(highlightPrefab, new Vector3(transform.position.x, transform.position.y, -1), Quaternion.identity, this.transform);
        //float net_scale = tutGridScript.net_scale;
        //Vector3 originalScale = highlightObject.transform.localScale;
        //highlightObject.transform.localScale = new Vector3(originalScale.x * net_scale, originalScale.y * net_scale, originalScale.z);
    }

    public void turnOffHighlight(){
        Destroy(highlightObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
