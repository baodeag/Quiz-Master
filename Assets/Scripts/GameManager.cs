using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    Quiz quiz;
    EndScreen endScreen;

    void Awake()
    {
        quiz = FindObjectOfType<Quiz>(); // Find the Quiz component in the scene
        endScreen = FindObjectOfType<EndScreen>(); // Find the EndScreen component in the scene
    }

    // Start is called before the first frame update
    void Start()
    {
        quiz.gameObject.SetActive(true); // Activate the Quiz component
        endScreen.gameObject.SetActive(false); // Deactivate the EndScreen component
    }

    // Update is called once per frame
    void Update()
    {
        if(quiz.isComplete)
        {
            quiz.gameObject.SetActive(false); // Deactivate the Quiz component when the quiz is complete
            endScreen.gameObject.SetActive(true); // Activate the EndScreen component to show the final score 
            endScreen.ShowFinalScore(); // Call the ShowFinalScore method to display the final score
        }
    }

    public void OnReplayLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Reload the current scene to replay the level
    }
}
