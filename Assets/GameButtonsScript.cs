using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameButtonsScript : MonoBehaviour
{
    public GameObject undoButton;
    public GameObject resetButton;
    public GameObject backButton;
    public GameObject verifyButton;
    public Canvas canvas;
    public float Scale_init = 1;
    public float cellSize;
    // Start is called before the first frame update
    void Start()
    {
        float canvas_scale = canvas.GetComponent<RectTransform>().localScale.x;
        float cellsize = cellSize * canvas_scale;
        if (StateNameController.periodValidityIndicator){
            Debug.Log("Here");
            verifyButton.SetActive(false);
            float starting_x = - 2 * cellsize / 2;
            undoButton.transform.position = new Vector3(starting_x + 2*cellsize, undoButton.transform.position.y, undoButton.transform.position.z);
            Vector3 original_scale = undoButton.transform.localScale;
            undoButton.transform.localScale = new Vector3(original_scale.x * Scale_init, original_scale.y * Scale_init, original_scale.z);
            resetButton.transform.position = new Vector3(starting_x + 1 * cellsize, resetButton.transform.position.y, resetButton.transform.position.z);
            original_scale = resetButton.transform.localScale;
            resetButton.transform.localScale = new Vector3(original_scale.x * Scale_init, original_scale.y * Scale_init, original_scale.z);
            backButton.transform.position = new Vector3(starting_x, backButton.transform.position.y, resetButton.transform.position.z);
            original_scale = backButton.transform.localScale;
            backButton.transform.localScale = new Vector3(original_scale.x * Scale_init, original_scale.y * Scale_init, original_scale.z);

        } else {
            Debug.Log("Or here");
            verifyButton.SetActive(true);
            float starting_x = - 3 * cellsize / 2;

            undoButton.transform.position = new Vector3(starting_x + 3*cellsize, undoButton.transform.position.y, undoButton.transform.position.z);
            Vector3 original_scale = undoButton.transform.localScale;
            undoButton.transform.localScale = new Vector3(original_scale.x * Scale_init, original_scale.y * Scale_init, original_scale.z);

            resetButton.transform.position = new Vector3(starting_x + 1 * cellsize, resetButton.transform.position.y, resetButton.transform.position.z);
            original_scale = resetButton.transform.localScale;
            resetButton.transform.localScale = new Vector3(original_scale.x * Scale_init, original_scale.y * Scale_init, original_scale.z);

            backButton.transform.position = new Vector3(starting_x, backButton.transform.position.y, resetButton.transform.position.z);
            original_scale = backButton.transform.localScale;
            backButton.transform.localScale = new Vector3(original_scale.x * Scale_init, original_scale.y * Scale_init, original_scale.z);

            verifyButton.transform.position = new Vector3(starting_x + 2 * cellsize, verifyButton.transform.position.y, verifyButton.transform.position.z);
            original_scale = verifyButton.transform.localScale;
            verifyButton.transform.localScale = new Vector3(original_scale.x * Scale_init, original_scale.y * Scale_init, original_scale.z);
        }
    }
//m_LocalPosition
    // Update is called once per frame
    void Update()
    {
        
    }
}
