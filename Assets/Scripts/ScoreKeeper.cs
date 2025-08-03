using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    int correctAnswers = 0; // Variable to store the number of correct answers
    int questionSeen = 0; // Variable to store the number of questions seen

    public int GetCorrectAnswers()
    {
        return correctAnswers; // Return the number of correct answers
    }

    public void IncrementCorrectAnswer()
    {
        correctAnswers++; // Increment the number of correct answers
    }
    public int GetQuestionSeen()
    {
        return questionSeen; // Return the number of questions seen
    }
    public void IncrementQuestionSeen()
    {
        questionSeen++; // Increment the number of questions seen
    }

    public int CalculateScore()
    {
        return Mathf.RoundToInt(correctAnswers / (float)questionSeen * 100); // Calculate the score as a percentage of correct answers out of total questions seen

    }
}
