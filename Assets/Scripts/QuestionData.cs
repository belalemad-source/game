// QuestionData.cs
using System.Collections.Generic;

[System.Serializable]
public class Question
{
    public string arabicWord;
    public string correctAnswer;
    public string[] wrongAnswers;
}

public static class QuestionData
{
    public static List<Question> GetAllQuestions()
    {
        return new List<Question>
        {
            // Numbers
            new Question { arabicWord = "One = ?", correctAnswer = "Un", wrongAnswers = new[] { "Deux", "Trois", "Quatre" } },
            new Question { arabicWord = "Two = ?", correctAnswer = "Deux", wrongAnswers = new[] { "Un", "Cinq", "Six" } },
            new Question { arabicWord = "Three = ?", correctAnswer = "Trois", wrongAnswers = new[] { "Sept", "Deux", "Huit" } },
            new Question { arabicWord = "Four = ?", correctAnswer = "Quatre", wrongAnswers = new[] { "Trois", "Neuf", "Dix" } },
            new Question { arabicWord = "Five = ?", correctAnswer = "Cinq", wrongAnswers = new[] { "Six", "Un", "Quatre" } },

            // Colors
            new Question { arabicWord = "Red = ?", correctAnswer = "Rouge", wrongAnswers = new[] { "Bleu", "Vert", "Jaune" } },
            new Question { arabicWord = "Blue = ?", correctAnswer = "Bleu", wrongAnswers = new[] { "Rouge", "Noir", "Blanc" } },
            new Question { arabicWord = "Green = ?", correctAnswer = "Vert", wrongAnswers = new[] { "Jaune", "Rouge", "Bleu" } },
            new Question { arabicWord = "Yellow = ?", correctAnswer = "Jaune", wrongAnswers = new[] { "Vert", "Blanc", "Noir" } },
            new Question { arabicWord = "Black = ?", correctAnswer = "Noir", wrongAnswers = new[] { "Blanc", "Bleu", "Rouge" } },

            // Greetings
            new Question { arabicWord = "Hello = ?", correctAnswer = "Bonjour", wrongAnswers = new[] { "Merci", "Au revoir", "Oui" } },
            new Question { arabicWord = "Goodbye = ?", correctAnswer = "Au revoir", wrongAnswers = new[] { "Bonjour", "Merci", "Non" } },
            new Question { arabicWord = "Thank you = ?", correctAnswer = "Merci", wrongAnswers = new[] { "Bonjour", "Oui", "Non" } },
            new Question { arabicWord = "Yes = ?", correctAnswer = "Oui", wrongAnswers = new[] { "Non", "Merci", "Bonjour" } },
            new Question { arabicWord = "No = ?", correctAnswer = "Non", wrongAnswers = new[] { "Oui", "Merci", "Au revoir" } },

            // Animals
            new Question { arabicWord = "Cat = ?", correctAnswer = "Chat", wrongAnswers = new[] { "Chien", "Oiseau", "Poisson" } },
            new Question { arabicWord = "Dog = ?", correctAnswer = "Chien", wrongAnswers = new[] { "Chat", "Lapin", "Cheval" } },
            new Question { arabicWord = "Bird = ?", correctAnswer = "Oiseau", wrongAnswers = new[] { "Poisson", "Chat", "Lapin" } },
            new Question { arabicWord = "Fish = ?", correctAnswer = "Poisson", wrongAnswers = new[] { "Oiseau", "Chien", "Cheval" } },
            new Question { arabicWord = "Horse = ?", correctAnswer = "Cheval", wrongAnswers = new[] { "Lapin", "Chat", "Chien" } },

            // Family
            new Question { arabicWord = "Mother = ?", correctAnswer = "Mere", wrongAnswers = new[] { "Pere", "Frere", "Soeur" } },
            new Question { arabicWord = "Father = ?", correctAnswer = "Pere", wrongAnswers = new[] { "Mere", "Soeur", "Frere" } },
            new Question { arabicWord = "Brother = ?", correctAnswer = "Frere", wrongAnswers = new[] { "Soeur", "Pere", "Mere" } },
            new Question { arabicWord = "Sister = ?", correctAnswer = "Soeur", wrongAnswers = new[] { "Frere", "Mere", "Pere" } },
        };
    }
}
