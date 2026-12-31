using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FadeScript : MonoBehaviour
{
    public Image fadeImage;
    // Start is called before the first frame update

    public IEnumerator FadeOut(float time)
    {
        float elapsedTime = 0;
        Color c = fadeImage.color;
        while (elapsedTime < time)
        {
            elapsedTime += Time.deltaTime;
            c.a = 1 - Mathf.Clamp01(elapsedTime / time);
            fadeImage.color = c;
            yield return null;
        }
    }

    public IEnumerator FadeIn(float time, string scene)
    {
        float elapsedTime = 0;
        Color c = fadeImage.color;
        while (elapsedTime < time)
        {
            elapsedTime += Time.deltaTime;
            c.a = Mathf.Clamp01(elapsedTime / time);
            fadeImage.color = c;
            yield return null;
        }
        SceneManager.LoadScene(scene);
    }

    public void StartFadeOut(float time)
    {
        StartCoroutine(FadeOut(time));
    }

    public void StartFadeIn(float time, string scene)
    {
        StartCoroutine(FadeIn(time, scene));
    }

    public void SetAlpha0()
    {
        SetAlpha(0);
    }

    public void SetAlpha1()
    {
        SetAlpha(1);
    }

    public void SetAlpha(float alpha)
    {
        Color c = fadeImage.color;
        c.a = alpha;
        fadeImage.color = c;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
