using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Quiz : MonoBehaviour
{
    [Header("Question")]
    [SerializeField] TextMeshProUGUI questionText; // Text component to display the question
    [SerializeField] List<QuestionSO> questions = new List<QuestionSO>(); // List to hold all the questions for the quiz
    QuestionSO currentQuestion; // Array to hold the questions for the quiz

    [Header("Answers")]
    [SerializeField] GameObject[] answerButtons; // Array to hold the answer buttons
    int correctAnswerIndex; // Variable to store the index of the correct answer
    bool hasAnsweredEarly = true; // Flag to indicate if the player has answered early

    [Header("Button colors")]
    [SerializeField] Sprite defaultAnswerSprite; // Variable to store the default sprite for the answer buttons
    [SerializeField] Sprite correctAnswerSprite; // Variable to store the sprite for the correct answer button

    [Header("Timer")]
    [SerializeField] Image timerImage; // Image component to display the timer
    Timer timer; // Timer component to manage the quiz timer

    [Header("Scoring")]
    [SerializeField] TextMeshProUGUI scoreText; // Text component to display the score
    ScoreKeeper scoreKeeper; // ScoreKeeper component to manage the score

    [Header("ProgressBar")]
    [SerializeField] Slider progressBar; // Slider component to display the progress of the quiz

    public bool isComplete;

    // Start is called before the first frame update
    void Awake()
    {
        timer = FindObjectOfType<Timer>(); // Find the Timer component in the scene
        scoreKeeper = FindObjectOfType<ScoreKeeper>(); // Find the ScoreKeeper component in the scene 
        progressBar.maxValue = questions.Count; // Set the maximum value of the progress bar to the number of questions
        progressBar.value = 0; // Initialize the progress bar value to 0
    }

    void Update()
    {
        timerImage.fillAmount = timer.fillFraction; // Update the fill amount of the timer image based on the timer's fill fraction
        if (timer.loadNextQuestion)
        {
            if (progressBar.value == progressBar.maxValue)
            {
                isComplete = true;
                return;
            }

            hasAnsweredEarly = false; // Reset the hasAnsweredEarly flag to false when loading the next question
            GetNextQuestion(); // If the timer indicates that the next question should be loaded, call the GetNextQuestion method
            timer.loadNextQuestion = false; // Reset the loadNextQuestion flag to false
        }
        else if(!hasAnsweredEarly && !timer.isAnsweringQuestion)
        {
            DisplayAnswer(-1);
            SetButtonState(false); // Disable all answer buttons if the player has not answered early and the timer is not answering a question
        }
    }

    public void OnAnswerSelected(int index)
    {
        hasAnsweredEarly = true; // Set the hasAnsweredEarly flag to true when an answer is selected
        DisplayAnswer(index); // Call the DisplayAnswer method to show the result of the selected answer
        SetButtonState(false); // Disable all answer buttons after an answer is selected
        timer.CancelTimer(); // Cancel the timer when an answer is selected
        scoreText.text = "Score: " + scoreKeeper.CalculateScore() + "%"; // Update the score text to display the current score
    }

    void DisplayQuestion()
    {
        questionText.text = currentQuestion.GetQuestion(); // Set the text of the questionText component to the question from the QuestionSO
        for (int i = 0; i < answerButtons.Length; i++) // Loop through each answer button
        {
            TextMeshProUGUI buttonText = answerButtons[i].GetComponentInChildren<TextMeshProUGUI>(); // Get the Text component from the current answer button
            buttonText.text = currentQuestion.GetAnswer(i); // Set the text of the current answer button to the corresponding answer from the QuestionSO
        }
    }

    void DisplayAnswer(int index)
    {
        Image buttonImage;

        if (index == currentQuestion.GetCorrectAnswerIndex())
        {
            questionText.text = "Correct!"; // If the selected answer index matches the correct answer index, display "Correct!"
            buttonImage = answerButtons[index].GetComponent<Image>(); // Get the Image component from the selected answer button
            buttonImage.sprite = correctAnswerSprite; // Change the sprite of the selected answer button to the correct answer sprite
            scoreKeeper.IncrementCorrectAnswer(); // Increment the score for a correct answer
        }
        else
        {
            correctAnswerIndex = currentQuestion.GetCorrectAnswerIndex(); // Get the correct answer index from the QuestionSO
            string correctAnswer = currentQuestion.GetAnswer(correctAnswerIndex); // Get the correct answer text from the QuestionSO
            questionText.text = "Sorry, the correct answer was:\n " + correctAnswer;

            buttonImage = answerButtons[correctAnswerIndex].GetComponent<Image>();
            buttonImage.sprite = correctAnswerSprite;
        }
    }

    void GetNextQuestion()
    {
        if(questions.Count > 0)
        {
            SetButtonState(true); // Enable all answer buttons for the next question
            SetDefaultButtonSprites(); // Reset the sprites of all answer buttons to the default sprite
            GetRandomQuestion();
            DisplayQuestion(); // Display the next question
            progressBar.value++; // Increment the progress bar value
            scoreKeeper.IncrementQuestionSeen(); // Increment the count of questions seen
        }
    }

    void GetRandomQuestion()
    {
        int index = Random.Range(0, questions.Count); // Get a random index from the questions list
        currentQuestion = questions[index]; // Set the current question to the randomly selected question

        if(questions.Contains(currentQuestion))
        {
            questions.Remove(currentQuestion); // Remove the current question from the list to avoid repetition
        }
    }

    void SetButtonState(bool state)
    {
        for (int i = 0; i < answerButtons.Length; i++)
        { 
            Button button = answerButtons[i].GetComponent<Button>(); // Get the Button component from the current answer button
            button.interactable = state; // Set the interactable state of the button
        }
    }
    void SetDefaultButtonSprites()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            Image buttonImage = answerButtons[i].GetComponent<Image>(); // Get the Image component from the current answer button
            buttonImage.sprite = defaultAnswerSprite; // Set the sprite of the current answer button to the default sprite
        }
    }


}
