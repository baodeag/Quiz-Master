using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Quiz Question", fileName = "New Question")] 

public class QuestionSO : ScriptableObject // This class is used to represent a question in the game
{
    [TextArea(2,6)]
    [SerializeField] string question = "Enter new question text here";
    [SerializeField] string[] answers = new string[4]; // Array to hold the answers, can be expanded if needed
    [SerializeField] int correctAnswerIndex; // Index of the correct answer in the answers array

    public string GetQuestion() //return value of question (void = nothing, string = text)
    {
        return question;
    }
    public string GetAnswer(int index) //return value of answer (void = nothing, string = text)
    {
        return answers[index];
    }

    public int GetCorrectAnswerIndex()
    {
        return correctAnswerIndex; //return value of correct answer index (void = nothing, int = number)
    }

}
