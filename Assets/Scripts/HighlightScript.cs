using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HighlightScript : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public float maxAlpha = 1.0f;//0.078125f;
    public float time = 0.5f;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnEnable(){
        StartCoroutine(Blink(time));
    }

    public IEnumerator Blink(float time){
        float elapsedTime = 0;
        Color c = spriteRenderer.color;
        while (true){
        elapsedTime = 0;
        while (elapsedTime < time)
        {
            elapsedTime += Time.deltaTime;
            c.a = (1 - Mathf.Clamp01(elapsedTime / time))*maxAlpha;
            spriteRenderer.color = c;
            yield return null;
        }
        elapsedTime = 0;
        while (elapsedTime < time){
            elapsedTime += Time.deltaTime;
            c.a = Mathf.Clamp01(elapsedTime / time)*maxAlpha;
            spriteRenderer.color = c;
            yield return null;
        }
        }


    }
}
