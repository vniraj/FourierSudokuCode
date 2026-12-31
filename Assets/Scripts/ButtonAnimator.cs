using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonAnimator : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject buttonText;
    void Start()
    {
        
    }

    void OnMouseDown(){
        buttonText.transform.position = new Vector3(buttonText.transform.position.x -  0.01f, buttonText.transform.position.y - 0.01f, buttonText.transform.position.z);
    }

    void OnMouseUp(){
        buttonText.transform.position = new Vector3(buttonText.transform.position.x +  0.01f, buttonText.transform.position.y + 0.01f, buttonText.transform.position.z);
    }

    

    // Update is called once per frame
    void Update()
    {
        
    }
}
