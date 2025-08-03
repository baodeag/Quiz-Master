using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] float timeToCompleteQuestion = 30f; // Time in seconds to complete the question
    [SerializeField] float timeToShowCorrectAnswer = 10f; // Time in seconds to show the correct answer after a question is answered

    public bool loadNextQuestion;
    public bool isAnsweringQuestion = false; // Flag to indicate if the player is currently answering a question
    public float fillFraction; // Fraction of the timer that is filled, used for UI purposes

    float timerValue;

    // Update is called once per frame
    void Update()
    {
       UpdateTimer(); // Call the UpdateTimer method to update the timer value 
    }

    public void CancelTimer()
    {
        timerValue = 0; // Reset the timer value to 0 when the timer is cancelled
    }

    void UpdateTimer()
    {
        timerValue -= Time.deltaTime; // Decrease the timer value by the time passed since the last frame
        if(isAnsweringQuestion)
        {
            if(timerValue > 0)
            {
                fillFraction = timerValue / timeToCompleteQuestion; // Calculate the fill fraction for the timer UI
            }
            else
            {
                isAnsweringQuestion = false;
                timerValue = timeToShowCorrectAnswer; // Reset the timer value to the time to show the correct answer
            }
        }
        else
        {
            if(timerValue > 0)
            {
                fillFraction = timerValue / timeToShowCorrectAnswer; 
            }
            else
            {
                isAnsweringQuestion = true; 
                timerValue = timeToCompleteQuestion;

                loadNextQuestion = true; // Set the flag to load the next question
            }
        }

        Debug.Log(isAnsweringQuestion + ": " + timerValue + " = " + fillFraction);
    }    


}
