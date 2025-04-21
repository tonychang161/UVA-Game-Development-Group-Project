using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class LogicScript : MonoBehaviour
{

    public int level = 1;
    public Text levelText;
    public GameObject gameOverScreen;

    public static LogicScript instance;

    // These functions ensure this script persists across scene loads:
    // - Awake(): Implements the singleton pattern to keep only one instance of the script alive,
    //            marks the GameObject to not be destroyed when loading a new scene,
    //            and sets up a callback to reinitialize scene-dependent UI elements.
    // - OnDestroy(): Cleans up the sceneLoaded callback to prevent memory leaks when the object is destroyed.
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject); //Avoid duplicate
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeUIElements();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitializeUIElements();
    }

    //This function is vital in finding and connecting the LogicScript to the UI elements in the scene.
    //It is called in Awake() and OnSceneLoaded() to ensure that the UI elements are correctly initialized whenever a new scene is loaded.
    //It finds the level text and game over screen (along with an abundance of other things to be added later) in the scene hierarchy,
    //and sets up logic related to it.
    void InitializeUIElements()
    {
        //This is the code that will need to be replicated if you need the logic script to interact with other UI elements in the scene.
        //For example, if you want to add a pause menu, you would need to find the pause menu in the scene and set it up here.
        //"LevelText" are the names of the UI elements in the scene hierarchy.
        levelText = GameObject.Find("LevelText")?.GetComponent<Text>();
        //If you have a component that is deactivated in the Canvas like the GameOverScreen, you can do this to find it.
        gameOverScreen = GameObject.Find("Canvas")?.transform.Find("GameOverScreen")?.gameObject;
        //We have to find the buttons in the GameOverScreen and set up their logic here.
        //This finds the button and adds a listener to it in runtime.
        Button restartButton = gameOverScreen?.transform.Find("RestartButton")?.GetComponent<Button>();
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(restartLevel);
        }
        else
        {
            Debug.LogError("RestartButton not found!");
        }

        //Make sure to have null checks in case you can't find the object in the scene.
        if (levelText != null)
        {
            levelText.text = "Level " + level.ToString();
        }
        else
        {
            Debug.LogError("LevelText not found!");
        }

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false); //Hide GameOverScreen initially
        }
        else
        {
            Debug.LogError("GameOverScreen not found!");
        }

    }

    //Switches the scene based on the build index of the next level (set in Unity).
    public void nextLevel()
    {
        level++;
        levelText.text = "Level " + level.ToString();

        //Load next level
        int nextLevelIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextLevelIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextLevelIndex);
        }
        else
        {
            Debug.Log("No more levels available.");
        }
    }

    public void restartLevel()
    {
        //Restart current level
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void restartGame()
    {
        //Restart game from level 1
        level = 1;
        //hasWon = false;
        SceneManager.LoadScene(0);
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }

}
