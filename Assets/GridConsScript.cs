using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms;
//using UnityEngine.UI;

public class GridConsScript : MonoBehaviour
{
    // Start is called before the first frame update
    public float x_init;
    public float y_init;
    public float scale_init;
    public TextAsset puzzlesJson;
    public TextAsset puzzlesJson4Hard;
    public TextAsset puzzlesJson4Easy;
    public TextAsset puzzlesJson4Medium;
    public TextAsset puzzlesJson6Hard;
    public TextAsset puzzlesJson6Easy;
    public TextAsset puzzlesJson6Medium;
    public TextAsset puzzlesJson8Hard;
    public TextAsset puzzlesJson8Easy;
    public TextAsset puzzlesJson8Medium;

    public int dimension = 4;
    public string difficulty;
    public GameObject buttonPrefab;
    public GameObject horizoneIndicatorPrefab;
    public GameObject vertzoneIndicatorPrefab;
    public float cellsize = 1.6f;
    public Canvas canvas;
    public TimerScript timerScript;

    GameObject[,] button_grid;
    GameObject[] horizone_indicators;
    IndicatorScript[] horizone_scripts;
    GameObject[] vertzone_indicators;
    IndicatorScript[] vertzone_scripts;
    int[,] value_grid;
    int[] horizone_values;
    int[] vertzone_values;
    int[] seed_xs;
    int[] seed_ys;
    //float stopwatch;
    bool victory = false;
    bool endgame_hint_is_being_displayed = false;

    List<Move> History = new List<Move>();

    

    void createGrid(){
        float scale = 5.0f/(dimension + 1);
        float canvas_scale = canvas.GetComponent<RectTransform>().localScale.x;
        button_grid = new GameObject[dimension, dimension];
        
        logMatrix(value_grid);
        float cellSize = cellsize * scale * canvas_scale;

        float starting_x = -dimension * cellSize / 2 + cellSize / 2 + x_init;
        float starting_y = -dimension * cellSize / 2 + cellSize / 2 + y_init;
        for (int i = 0; i < dimension; i++){
            for (int j = 0; j < dimension; j++){
                button_grid[i, j] = Instantiate(buttonPrefab, new Vector3(starting_x + i*cellSize + cellSize/2, starting_y + j*cellSize, 0), Quaternion.identity, this.transform);
                Vector3 original_scale = button_grid[i, j].transform.localScale;
                button_grid[i, j].transform.localScale = new Vector3(original_scale.x * scale * scale_init, original_scale.y * scale * scale_init, original_scale.z);
                button_grid[i, j].GetComponent<ButtonScript>().gridConsScript = this;
                button_grid[i, j].GetComponent<ButtonScript>().x = i;
                button_grid[i, j].GetComponent<ButtonScript>().y = j;
                ButtonScript button_script = button_grid[i, j].GetComponent<ButtonScript>();
                button_script.setValue(value_grid[i,j]);
                button_script.timerScript = timerScript;
                //value_grid[x,y]
            }
        }



        horizone_indicators = new GameObject[dimension];
        horizone_scripts = new IndicatorScript[dimension];
        vertzone_indicators = new GameObject[dimension];
        vertzone_scripts = new IndicatorScript[dimension];
        for (int i = 0; i < dimension; i++){
            horizone_indicators[i] = Instantiate(horizoneIndicatorPrefab, new Vector3(starting_x + i*cellSize + cellSize/2, starting_y - cellSize, 0), Quaternion.identity, this.transform);
            Vector3 original_scale = horizone_indicators[i].transform.localScale;
            horizone_indicators[i].transform.localScale = new Vector3(original_scale.x * scale * scale_init, original_scale.y * scale * scale_init, original_scale.z);
            horizone_scripts[i] = horizone_indicators[i].GetComponent<IndicatorScript>();
            horizone_scripts[i].setValue(horizone_values[i]);

            vertzone_indicators[i] = Instantiate(vertzoneIndicatorPrefab, new Vector3(starting_x - cellSize + cellSize/2, starting_y + i*cellSize , 0), Quaternion.identity, this.transform);
            original_scale = vertzone_indicators[i].transform.localScale;
            vertzone_indicators[i].transform.localScale = new Vector3(original_scale.x * scale * scale_init, original_scale.y * scale * scale_init, original_scale.z);
            vertzone_scripts[i] = vertzone_indicators[i].GetComponent<IndicatorScript>();
            vertzone_scripts[i].setValue(vertzone_values[i]);
        }

        for (int i = 0; i < seed_xs.Length; i++){
            //SWAP IS HAPPENING HERE.
            int y = seed_xs[i];
            int x = seed_ys[i];
            button_grid[x, y].GetComponent<ButtonScript>().isSeed = true;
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
                    if (StateNameController.periodValidityIndicator){
                    horizone_scripts[i].setColor("red");}
                } else {
                    if (StateNameController.periodValidityIndicator){
                    horizone_scripts[i].setColor("green");}
                    n_correct_horizones++;
                }
            } else {
                horizone_scripts[i].setColor("gray");
            }
            if (!isNan(column)){
                int vertzone = calculateHorizone(column);
                if (vertzone != vertzone_values[i]){
                    if (StateNameController.periodValidityIndicator){
                    vertzone_scripts[i].setColor("red");}
                } else {
                    if (StateNameController.periodValidityIndicator){
                    vertzone_scripts[i].setColor("green");}
                    n_correct_horizones++;
                }
            } else {
                vertzone_scripts[i].setColor("gray");
            }
        }
        return n_correct_horizones == 2 * dimension;
    }

    public void ForceCheckPeriodColours(){
        //rows are vertical in this context.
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
    }

    int[] checkRowsPeriods(){
        int[] horizone_values_ = new int[dimension];
        for (int i = 0; i < dimension; i++){
            int[] row = new int[dimension];
            for (int j = 0; j < dimension; j++){
                row[j] = value_grid[i, j];
            }
            horizone_values_[i] = calculateHorizone(row);
        }
        return horizone_values_;
    }

    int[] checkColumnsPeriods(){
        int[] vertzone_values_ = new int[dimension];
        for (int i = 0; i < dimension; i++){
            int[] column = new int[dimension];
            for (int j = 0; j < dimension; j++){
                column[j] = value_grid[j, i];
            }
            vertzone_values_[i] = calculateHorizone(column);
        }
        return vertzone_values_;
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
        int previous_value = value_grid[x, y];
        if (value == 1 && History.Count > 0 && History[History.Count - 1].x == x && History[History.Count - 1].y == y && History[History.Count - 1].new_value == 0){
            Move last_move = History[History.Count - 1];
            last_move.new_value = 1;
            History[History.Count - 1] = last_move;
        } else {
        Move move = new Move();
        move.x = x;
        move.y = y;
        move.previous_value = previous_value;
        move.new_value = value;
        History.Add(move);
        }

        if (!StateNameController.periodValidityIndicator){
            horizone_scripts[x].setColor("gray");
            vertzone_scripts[y].setColor("gray");
        }

        value_grid[x, y] = value;
        if (value == 0){
            StartCoroutine(DelayVictoryCheck(0.6f));
        } else {
            StartCoroutine(DelayVictoryCheck(0.3f));
        }
    }

    IEnumerator EndGameHintCoroutine(){
        if (endgame_hint_is_being_displayed){
            yield break;
        }

        endgame_hint_is_being_displayed = true;
        yield return new WaitForSeconds(0.8f);
        if (victory){
            endgame_hint_is_being_displayed = false;
            yield break;
        }

        bool found_erroneous = false;
        int[] horizone_values_ = checkRowsPeriods();
        for (int i = 0; i < dimension; i++){
            if (horizone_values[i] != horizone_values_[i]){
                horizone_scripts[i].setColor("red");
                found_erroneous = true;
                int required_period = horizone_values[i];
                int entered_period = horizone_values_[i];
                timerScript.endgame_hint_is_being_displayed = true;
                timerScript.hint_text = "The pattern entered in this column repeats after every "+ entered_period.ToString() +" cells but it should have a period of " + required_period.ToString();
                StartCoroutine(HintHighlighterCoroutine(i, "row", entered_period));
                yield break;
            }
            if (found_erroneous){
                yield break;
            }
        }

        int[] vertzone_values_ = checkColumnsPeriods();
        for (int i = 0; i < dimension; i++){
            if (vertzone_values[i] != vertzone_values_[i]){
                vertzone_scripts[i].setColor("red");
                found_erroneous = true;
                int required_period = vertzone_values[i];
                int entered_period = vertzone_values_[i];
                timerScript.hint_text = "The pattern entered in this row repeats after every "+ entered_period.ToString() +" cells but it should have a period of " + required_period.ToString();
                timerScript.endgame_hint_is_being_displayed = true;
                
                StartCoroutine(HintHighlighterCoroutine(i, "column", entered_period));
                yield break;
            }
            if (found_erroneous){
                yield break;
            }
        }
    }

    IEnumerator HintHighlighterCoroutine(int index, string row_or_column, int entered_period){
        int[,] index_sections = new int[dimension/entered_period+1, entered_period];
        int kk = 0;
        for (int ii = 0; ii < dimension/entered_period+1; ii++){
            for (int jj = 0; jj < entered_period; jj++){
                index_sections[ii, jj] = kk;
                kk++;
            }
        }

        if (row_or_column == "row"){
            int[] horizone_values_ = checkRowsPeriods();
            int entered_period_ = horizone_values_[index];
            int required_period = horizone_values[index];
            while(entered_period_ == entered_period && !isNan(value_grid)){
                for (int ii = 0; ii < dimension/entered_period+1; ii++ ){
                    for (int jj = 0; jj < entered_period; jj++){
                        if (index_sections[ii, jj] < dimension){
                            button_grid[index, index_sections[ii, jj]].GetComponent<ButtonScript>().blink(0.8f);
                        }
                    }
                    yield return new WaitForSeconds(0.8f);
                }
                entered_period_ = checkRowsPeriods()[index];
            }
        } else if (row_or_column == "column"){
            int[] vertzone_values_ = checkColumnsPeriods();
            int entered_period_ = vertzone_values_[index];
            int required_period = vertzone_values[index];
            while(entered_period_ == entered_period && !isNan(value_grid)){
                for (int ii = 0; ii < dimension/entered_period+1; ii++){
                    for (int jj = 0; jj < entered_period; jj++){
                        if (index_sections[ii, jj] < dimension){
                            button_grid[index_sections[ii, jj], index].GetComponent<ButtonScript>().blink(0.8f);
                        }
                    }
                    yield return new WaitForSeconds(0.8f);
                }
                entered_period_ = checkColumnsPeriods()[index];
            }
        }
        endgame_hint_is_being_displayed = false;
        timerScript.endgame_hint_is_being_displayed = false;
    }

    IEnumerator DelayVictoryCheck(float delay){
        //to avoid false checks while transitioning to
        float elapsed_time = 0;
        while (elapsed_time < delay){
            elapsed_time += Time.deltaTime;
            yield return null;
        }

        victory = CalculatePeriodColours();
        if (victory){
            RecordVictoryTime();
            StartCoroutine(VictorySceneCoroutine());
        }
    }

    void RecordVictoryTime(){
        timerScript.stopTimer();
        Debug.Log("Victory!");
        StateNameController.millisecondsTaken = (timerScript.time*1000f);
        if (StateNameController.LoadDailyPuzzle){
            int date = System.DateTime.Now.Day;
            if (date != StateNameController.date_of_last_puzzle){
                StateNameController.is4Solved = false;
                StateNameController.is6Solved = false;
                StateNameController.is8Solved = false;
                StateNameController.date_of_last_puzzle = date;
            StateNameController.month_of_last_puzzle = System.DateTime.Now.Month;
            StateNameController.year_of_last_puzzle = System.DateTime.Now.Year;
            }
            if (dimension == 4){
                StateNameController.is4Solved = true;
            } else if (dimension == 6){
                StateNameController.is6Solved = true;
            } else if (dimension == 8){
                StateNameController.is8Solved = true;
            }
            
        }
    }

    IEnumerator VictorySceneCoroutine(){
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < dimension; i++){
            for (int j = 0; j < dimension; j++){
                button_grid[i, j].GetComponent<ButtonScript>().setValue(-1);
                yield return new WaitForSeconds(0.01f/(dimension*dimension));
            }
        }

        for (int i = 0; i < dimension; i++){
            for (int j = 0; j < dimension; j++){
                button_grid[i, j].GetComponent<ButtonScript>().setValue((i+j)%2);
                yield return new WaitForSeconds(0.01f/(dimension*dimension));
            }
        }

        LoadVictoryScene();
    }

    void LoadVictoryScene(){
        SceneManager.LoadScene("Victory Scene");
    }

    public void undo(){
        if (History.Count > 0){
            Move move = History[History.Count - 1];
            History.RemoveAt(History.Count - 1);
            value_grid[move.x, move.y] = move.previous_value;
            button_grid[move.x, move.y].GetComponent<ButtonScript>().setValue(move.previous_value);
            if(!StateNameController.periodValidityIndicator){
                horizone_scripts[move.x].setColor("gray");
                vertzone_scripts[move.y].setColor("gray");
            }
            CalculatePeriodColours();
        }
    }

    public void reset(){
        while (History.Count > 0){
            undo();
        }
    }



    void Start()
    {
        //stopwatch = 0;
        dimension = StateNameController.dimension;
        
        if (StateNameController.LoadDailyPuzzle){
            difficulty = CalculateTodaysDifficulty();
            LoadJSONPuzzlesDaily();
        } else {
            difficulty = StateNameController.difficulty;
            LoadJSONPuzzles();
        }
        Debug.Log(dimension.ToString());
        //SetRandomCode();
        createGrid();
    }

    string CalculateTodaysDifficulty(){
        int day = System.DateTime.Now.Day;
        int month = System.DateTime.Now.Month;
        int year = System.DateTime.Now.Year;
        int seed = day + month + year + dimension;
        Random.InitState(seed);
        int random = Random.Range(0, 100);
        if (random < 11){
            return "easy";
        } else if (random < 66){
            return "medium";
        } else {
            return "hard";
        }
    }

    void LoadJSONPuzzles(){
        TextAsset puzzlesJson_selected = new TextAsset();
        if (dimension == 6){
            if (difficulty == "easy"){
                puzzlesJson_selected = puzzlesJson6Easy;
            } else if (difficulty == "hard"){
                puzzlesJson_selected = puzzlesJson6Hard;
            } else {
                puzzlesJson_selected = puzzlesJson6Medium;
            }
        } else if (dimension == 8){
            if (difficulty == "easy"){
                puzzlesJson_selected = puzzlesJson8Easy;
            } else if (difficulty == "hard"){
                puzzlesJson_selected = puzzlesJson8Hard;
            } else {
            puzzlesJson_selected = puzzlesJson8Medium;
            }
        } else if (dimension == 4){
            if (difficulty == "easy"){
                puzzlesJson_selected = puzzlesJson4Easy;
            } else if (difficulty == "hard"){
                puzzlesJson_selected = puzzlesJson4Hard;
            } else {
            puzzlesJson_selected = puzzlesJson4Medium;
            }
        } else {
            puzzlesJson_selected = puzzlesJson;
        }
        string json = puzzlesJson_selected.ToString();
        UnsolvedPuzzles puzzles = JsonUtility.FromJson<UnsolvedPuzzles>(json);
        UnsolvedPuzzle puzzle = puzzles.puzzles[Random.Range(0, puzzles.puzzles.Length)];
        dimension = puzzle.dimension;
        value_grid = new int[dimension, dimension];
        for (int i = 0; i < dimension; i++){
            for (int j = 0; j < dimension; j++){
                value_grid[i, j] = -1;
            }
        }
        seed_xs = puzzle.xs;
        seed_ys = puzzle.ys;
        for (int i = 0; i < puzzle.xs.Length; i++){
            int y = puzzle.xs[i];
            int x = puzzle.ys[i];
            int value = puzzle.values[i];
            value_grid[x, y] = value;
        }
        horizone_values = puzzle.horizones;
        vertzone_values = puzzle.vertzones;
    }

    void LoadJSONPuzzlesDaily(){
        TextAsset puzzlesJson_selected = new TextAsset();
        if (dimension == 6){
            if (difficulty == "easy"){
                puzzlesJson_selected = puzzlesJson6Easy;
            } else if (difficulty == "hard"){
                puzzlesJson_selected = puzzlesJson6Hard;
            } else {
                puzzlesJson_selected = puzzlesJson6Medium;
            }
        } else if (dimension == 8){
            if (difficulty == "easy"){
                puzzlesJson_selected = puzzlesJson8Easy;
            } else if (difficulty == "hard"){
                puzzlesJson_selected = puzzlesJson8Hard;
            } else {
            puzzlesJson_selected = puzzlesJson8Medium;
            }
        } else if (dimension == 4){
            if (difficulty == "easy"){
                puzzlesJson_selected = puzzlesJson4Easy;
            } else if (difficulty == "hard"){
                puzzlesJson_selected = puzzlesJson4Hard;
            } else {
            puzzlesJson_selected = puzzlesJson4Medium;
            }
        } else {
            puzzlesJson_selected = puzzlesJson;
        }
        string json = puzzlesJson_selected.ToString();
        UnsolvedPuzzles puzzles = JsonUtility.FromJson<UnsolvedPuzzles>(json);
        int max_index = puzzles.puzzles.Length;
        int day = System.DateTime.Now.Day;
        int month = System.DateTime.Now.Month;
        int year = System.DateTime.Now.Year;
        int seed = day + month + year + dimension;
        Random.InitState(seed);
        int random = Random.Range(0, max_index);

        UnsolvedPuzzle puzzle = puzzles.puzzles[random];
        value_grid = new int[dimension, dimension];
        for (int i = 0; i < dimension; i++){
            for (int j = 0; j < dimension; j++){
                value_grid[i, j] = -1;
            }
        }
        
        seed_xs = puzzle.xs;
        seed_ys = puzzle.ys;
        for (int i = 0; i < puzzle.xs.Length; i++){
            int y = seed_xs[i];
            int x = seed_ys[i];
            int value = puzzle.values[i];
            value_grid[x, y] = value;

        }
        horizone_values = puzzle.horizones;
        vertzone_values = puzzle.vertzones;
    }

    // Update is called once per frame
    void Update()
    {   
        if (Input.GetKeyDown(KeyCode.Escape)){
            if (StateNameController.LoadDailyPuzzle){
                SceneManager.LoadScene("Secondary Menu Scene");
            } else {
                SceneManager.LoadScene("Difficulty Scene");
            }
        }
        if (!isNan(value_grid)){
            if (!endgame_hint_is_being_displayed){
            StartCoroutine(EndGameHintCoroutine());
            }
        } else {
            timerScript.endgame_hint_is_being_displayed = false;
        }
    }

    void logMatrix(int[,] matrix){
        string log = "";
        for (int i = 0; i < matrix.GetLength(0); i++){
            for (int j = 0; j < matrix.GetLength(1); j++){
                log += matrix[i, j].ToString() + " ";
            }
            log += "\n";
        }
        Debug.Log(log);
    }

    void logMatrix(int[] matrix){
        string log = "";
        for (int i = 0; i < matrix.Length; i++){
            log += matrix[i].ToString() + " ";
        }
        Debug.Log(log);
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

    struct Move{
        public int x;
        public int y;
        public int previous_value;
        public int new_value;
    }
}
