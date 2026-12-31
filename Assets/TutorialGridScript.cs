using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialGridScript : MonoBehaviour
{
    public float x_init;
    public float y_init;
    public float scale_init;
    public float net_scale;

    public GameObject buttonPrefab;
    public GameObject horizoneIndicatorPrefab;
    public GameObject vertzoneIndicatorPrefab;
    public float cellsize = 1.6f;
    public Canvas canvas;
    public TMP_Text dialogues;
    public FadeScript fadeScript;

    GameObject[,] button_grid;
    GameObject[] horizone_indicators;
    IndicatorScript[] horizone_scripts;
    GameObject[] vertzone_indicators;
    IndicatorScript[] vertzone_scripts;

    int dimension = 4;

    int[,] value_grid;
    int[] horizone_values;
    int[] vertzone_values;
    int[] seed_xs;
    int[] seed_ys;
    bool victory = false;

    bool tapped = false;
    
    void createGrid(){
        float scale = 5.0f/(dimension + 1);
        float canvas_scale = canvas.GetComponent<RectTransform>().localScale.x;
        button_grid = new GameObject[dimension, dimension];
        
        float cellSize = cellsize * scale * canvas_scale;
        net_scale = scale * scale_init;

        float starting_x = -dimension * cellSize / 2 + cellSize / 2 + x_init;
        float starting_y = -dimension * cellSize / 2 + cellSize / 2 + y_init;
        for (int i = 0; i < dimension; i++){
            for (int j = 0; j < dimension; j++){
                button_grid[i, j] = Instantiate(buttonPrefab, new Vector3(starting_x + i*cellSize + cellSize/2, starting_y + j*cellSize, 0), Quaternion.identity, this.transform);
                Vector3 original_scale = button_grid[i, j].transform.localScale;
                button_grid[i, j].transform.localScale = new Vector3(original_scale.x * scale * scale_init, original_scale.y * scale * scale_init, original_scale.z);
                button_grid[i, j].GetComponent<ButtonScript>().isTutorial = true;
                button_grid[i, j].GetComponent<ButtonScript>().tutGridScript = this;
                button_grid[i, j].GetComponent<ButtonScript>().x = i;
                button_grid[i, j].GetComponent<ButtonScript>().y = j;
                ButtonScript button_script = button_grid[i, j].GetComponent<ButtonScript>();
                button_script.setValue(value_grid[i,j]);
                //value_grid[x,y]
            }
        }
        //TESTING
        //button_grid[2, 3].GetComponent<ButtonScript>().turnOnHighlight();

        Debug.Log(horizone_values[0].ToString());

        horizone_indicators = new GameObject[dimension];
        horizone_scripts = new IndicatorScript[dimension];
        vertzone_indicators = new GameObject[dimension];
        vertzone_scripts = new IndicatorScript[dimension];
        for (int i = 0; i < dimension; i++){
            horizone_indicators[i] = Instantiate(horizoneIndicatorPrefab, new Vector3(starting_x + i*cellSize + cellSize/2, starting_y - cellSize, 0), Quaternion.identity, this.transform);
            Vector3 original_scale = horizone_indicators[i].transform.localScale;
            horizone_indicators[i].transform.localScale = new Vector3(original_scale.x * scale * scale_init, original_scale.y * scale * scale_init, original_scale.z);
            horizone_scripts[i] = horizone_indicators[i].GetComponent<IndicatorScript>();
            horizone_scripts[i].tutGridScript = this;
            horizone_scripts[i].setValue(horizone_values[i]);

            vertzone_indicators[i] = Instantiate(vertzoneIndicatorPrefab, new Vector3(starting_x - cellSize + cellSize/2, starting_y + i*cellSize , 0), Quaternion.identity, this.transform);
            original_scale = vertzone_indicators[i].transform.localScale;
            vertzone_indicators[i].transform.localScale = new Vector3(original_scale.x * scale * scale_init, original_scale.y * scale * scale_init, original_scale.z);
            vertzone_scripts[i] = vertzone_indicators[i].GetComponent<IndicatorScript>();
            vertzone_scripts[i].tutGridScript = this;
            vertzone_scripts[i].setValue(vertzone_values[i]);
        }
        //horizone_scripts[2].turnOnHighlight();

        // for (int i = 0; i < seed_xs.Length; i++){
        //     //SWAP IS HAPPENING HERE.
        //     int y = seed_xs[i];
        //     int x = seed_ys[i];
        //     button_grid[x, y].GetComponent<ButtonScript>().isSeed = true;
        // }
        for (int i = 0; i < dimension; i++){
            for (int j = 0; j < dimension; j++){
                button_grid[i, j].GetComponent<ButtonScript>().isSeed = true;
            }
        }

        CalculatePeriodColours();
    }

    bool CalculatePeriodColours(){
        int n_correct_horizones = 0;
        for (int i = 0; i < dimension; i++){
            int[] row = new int[dimension];
            int[] column = new int[dimension];
            for (int j = 0; j < dimension; j++){
                row[j] = value_grid[i, j];
                column[j] = value_grid[j, i];
            }
            if (!isNan(row)){
                int horizone = calculateHorizone(row);
                if (horizone != horizone_values[i]){
                    horizone_scripts[i].setColor("red");
                } else {
                    horizone_scripts[i].setColor("green");
                    n_correct_horizones++;
                }
            } else {
                horizone_scripts[i].setColor("gray");
            }
            if (!isNan(column)){
                int vertzone = calculateHorizone(column);
                if (vertzone != vertzone_values[i]){
                    vertzone_scripts[i].setColor("red");
                } else {
                    vertzone_scripts[i].setColor("green");
                    n_correct_horizones++;
                }
            } else {
                vertzone_scripts[i].setColor("gray");
            }
        }
        return n_correct_horizones == 2 * dimension;
    }

    bool isNan(int[] array){
        for (int i = 0; i < array.Length; i++){
            if (array[i] == -1){
                return true;
            }
        }
        return false;
    }

    bool isNan(int[,] array){
        for (int i = 0; i < array.GetLength(0); i++){
            for (int j = 0; j < array.GetLength(1); j++){
                if (array[i, j] == -1){
                    return true;
                }
            }
        }
        return false;
    }

    int calculateHorizone(int[] array){
        //This one doesn't care about NaN (-1) values.
        int n = array.Length;
        for (int period = 1; period <= n; period++){
            bool repeated = true;
            int n_periods = n / period;
            int remainder = n % period;
            for (int i = 0; i < period; i++){
                int extra = (i < remainder) ? 1 : 0;
                List<int> subset = new List<int>();
                for (int j = 0; j < n_periods + extra; j++){
                    int index = i + period * j;
                    subset.Add(array[index]);
                }
                if (subset.Distinct().Count() != 1){
                    repeated = false;
                    break;
                }
            }
            if (repeated){
                return period;
            }
        }
        return n;
    }

    public void setButtonValue(int x, int y, int value){
        value_grid[x, y] = value;
        victory = CalculatePeriodColours();
    }

    // Start is called before the first frame update
    void Start()
    {
        value_grid = new int[,]{{-1, -1, -1, -1}, {-1, 1, 1, 1}, {-1, 0, 1, 0}, {-1, 0, 0, 1}};
        vertzone_values = new int[]{3, 4, 3, 3};
        horizone_values = new int[]{2, 1, 3, 4};


        createGrid();
        StartCoroutine(Step1());
    }

    void OnMouseDown(){
        tapped = true;
    }

    public IEnumerator Step1(){
        dialogues.text = "The aim is to fill the grid, while following some rules. Tap on the highlighted cell once to make it yellow.";
        button_grid[0, 1].GetComponent<ButtonScript>().turnOnHighlight();
        button_grid[0, 1].GetComponent<ButtonScript>().isSeed = false;
        while(value_grid[0,1] != 0){
            yield return new WaitForSeconds(0.01f);
        }
        button_grid[0, 1].GetComponent<ButtonScript>().turnOffHighlight();
        button_grid[0, 1].GetComponent<ButtonScript>().isSeed = true;
        StartCoroutine(Step2());
    }

    public IEnumerator Step2(){
        dialogues.text = "Uh, Oh! That seems to have caused a problem. Tap on it again to turn it blue.";
        button_grid[0, 1].GetComponent<ButtonScript>().turnOnHighlight();
        button_grid[0, 1].GetComponent<ButtonScript>().isSeed = false;
        while(value_grid[0,1] != 1){
            yield return new WaitForSeconds(0.01f);
        }
        button_grid[0, 1].GetComponent<ButtonScript>().turnOffHighlight();
        button_grid[0, 1].GetComponent<ButtonScript>().isSeed = true;
        StartCoroutine(Step3());
    }

    public IEnumerator Step3(){
        dialogues.text = "The numbers indicate the period of repetition in the corresponding row/column. Confused? Tap to continue.";
        // tapped = false;
        // while (!tapped){
        //     yield return new WaitForSeconds(0.01f);
        // }
        float time_elapsed = 0f;
        while (time_elapsed < 7){
            int time_elapsed_int = 7 - (int)time_elapsed;
            dialogues.text = "The numbers indicate the PERIOD OF REPETITION in the corresponding row/column. Confused? (" + time_elapsed_int.ToString() + ")";
            time_elapsed += Time.deltaTime;
            yield return null;
        }
        dialogues.text = "Look at the highlighted column. It has a period of 2. So, 2 cells away from the blue cell along the column should be another blue cell!";
        button_grid[0, 1].GetComponent<ButtonScript>().turnOnHighlight();
        button_grid[0, 3].GetComponent<ButtonScript>().turnOnHighlight();
        button_grid[0, 3].GetComponent<ButtonScript>().isSeed = false;
        horizone_scripts[0].turnOnHighlight();
        while(value_grid[0, 3] != 1){
            yield return new WaitForSeconds(0.01f);
        }
        button_grid[0, 1].GetComponent<ButtonScript>().turnOffHighlight();
        button_grid[0, 3].GetComponent<ButtonScript>().turnOffHighlight();
        button_grid[0, 3].GetComponent<ButtonScript>().isSeed = true;
        horizone_scripts[0].turnOffHighlight();
        StartCoroutine(Step4());
    }

    public IEnumerator Step4(){
        dialogues.text = "A period of 1 is easy.";
        button_grid[1, 1].GetComponent<ButtonScript>().turnOnHighlight();
        button_grid[1, 0].GetComponent<ButtonScript>().turnOnHighlight();
        horizone_scripts[1].turnOnHighlight();
        button_grid[1, 0].GetComponent<ButtonScript>().isSeed = false;
        while (value_grid[1, 0] != 1){
            yield return new WaitForSeconds(0.01f);
        }
        button_grid[1, 1].GetComponent<ButtonScript>().turnOffHighlight();
        button_grid[1, 0].GetComponent<ButtonScript>().turnOffHighlight();
        horizone_scripts[1].turnOffHighlight();
        button_grid[1, 0].GetComponent<ButtonScript>().isSeed = true;
        StartCoroutine(Step5());
    }

    public IEnumerator Step5(){
        dialogues.text = "These cells are 3 apart, and the period of the row is also 3.";
        button_grid[0, 2].GetComponent<ButtonScript>().turnOnHighlight();
        button_grid[3, 2].GetComponent<ButtonScript>().turnOnHighlight();
        vertzone_scripts[2].turnOnHighlight();
        button_grid[0, 2].GetComponent<ButtonScript>().isSeed = false;
        while (value_grid[0, 2] != 0){
            yield return new WaitForSeconds(0.01f);
        }
        button_grid[3, 2].GetComponent<ButtonScript>().turnOffHighlight();
        button_grid[0, 2].GetComponent<ButtonScript>().turnOffHighlight();
        vertzone_scripts[2].turnOffHighlight();
        button_grid[0, 2].GetComponent<ButtonScript>().isSeed = true;
        StartCoroutine(Step6());
    }

    public IEnumerator Step6(){
        dialogues.text = "Green implies correct period and red implies incorrect period. To make the game more fun, this is turned off in the settings menu by default.";
        button_grid[0, 2].GetComponent<ButtonScript>().turnOnHighlight();
        button_grid[0, 0].GetComponent<ButtonScript>().turnOnHighlight();
        horizone_scripts[0].turnOnHighlight();
        button_grid[0, 0].GetComponent<ButtonScript>().isSeed = false;
        while (value_grid[0, 0] != 0){
            yield return new WaitForSeconds(0.01f);
        }
        button_grid[0, 0].GetComponent<ButtonScript>().turnOffHighlight();
        button_grid[0, 2].GetComponent<ButtonScript>().turnOffHighlight();
        horizone_scripts[0].turnOffHighlight();
        button_grid[0, 0].GetComponent<ButtonScript>().isSeed = true;
        StartCoroutine(Step7());
    }

    public IEnumerator Step7(){
        dialogues.text = "Putting a blue here would make the period of the column 3. (Why?) Hence, this cell must be yellow.";
        button_grid[3, 3].GetComponent<ButtonScript>().turnOnHighlight();
        button_grid[3, 0].GetComponent<ButtonScript>().turnOnHighlight();
        horizone_scripts[3].turnOnHighlight();
        button_grid[3, 0].GetComponent<ButtonScript>().isSeed = false;
        while (value_grid[3, 0] != 0){
            yield return new WaitForSeconds(0.01f);
        }
        button_grid[3, 3].GetComponent<ButtonScript>().turnOffHighlight();
        button_grid[3, 0].GetComponent<ButtonScript>().turnOffHighlight();
        horizone_scripts[3].turnOffHighlight();
        button_grid[3, 0].GetComponent<ButtonScript>().isSeed = true;
        StartCoroutine(Step8());
    }  

    public IEnumerator Step8(){
        dialogues.text = "Try finishing this.";
        button_grid[2, 0].GetComponent<ButtonScript>().isSeed = false;
        while (value_grid[2, 0] != 0){
            yield return new WaitForSeconds(0.01f);
        }
        button_grid[2, 0].GetComponent<ButtonScript>().isSeed = true;
        StartCoroutine(Step9());     
    }

    public IEnumerator Step9(){
        dialogues.text = "Done!";
        float time_elapsed = 0f;
        while (time_elapsed < 1){
            time_elapsed += Time.deltaTime;
            yield return null;
        }
        fadeScript.SetAlpha0();
        fadeScript.StartFadeIn(0.05f, "Main Menu Scene");

    }



    

    

    // Update is called once per frame
    void Update()
    {
        
    }

    [System.Serializable]
    class UnsolvedPuzzles{
        public UnsolvedPuzzle[] puzzles;
    }

    [System.Serializable]
    class UnsolvedPuzzle{
        public int[] xs;
        public int[] ys;
        public int[] values;
        public int[] horizones;
        public int[] vertzones;
        public int dimension;
    }
}
