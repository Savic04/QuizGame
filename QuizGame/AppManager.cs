
using System.IO;
using System.Text.Json;

namespace QuizGame;
public class AppManager
{

    private static readonly string AppName = "QuizGame";
    private static readonly string AppDataPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        AppName
    );

    public AppManager()
    {
        if (!Directory.Exists(AppDataPath))
        {
            Directory.CreateDirectory(AppDataPath);
        }
    }

    public void SaveQuiz(Quiz quiz)
    {
        string safeTitle = string.Join("_", quiz.Title.Split(Path.GetInvalidFileNameChars()));
        string filePath = Path.Combine(AppDataPath, $"{safeTitle}.json");

        var options = new JsonSerializerOptions { WriteIndented = true };
        try
        {
            string jsonString = JsonSerializer.Serialize(quiz, options);
            File.WriteAllText(filePath, jsonString);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Kunde inte spara quiz: {ex.Message}");
        }
    }

    public Quiz LoadQuiz(string fileNameWithExtension)
    {
        string filePath = Path.Combine(AppDataPath, fileNameWithExtension);
        if (!File.Exists(filePath)) return null;

        try
        {
            string jsonString = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<Quiz>(jsonString);
        }
        catch { return null; }
    }

    public List<string> GetAllQuizFileNames()
    {
        List<string> fileNames = new List<string>();
        try
        {
            string[] files = Directory.GetFiles(AppDataPath, "*.json");

            foreach (string filePath in files)
            {
                fileNames.Add(Path.GetFileName(filePath));
            }
        }
        catch { }

        return fileNames;
    }


    private Quiz currentQuiz;
    private List<Question> randomQuestion;
    private int Question = 0;
    private int correctAnswer = 0;

    public int TotalQuestions
    {
        get
        {
            if (randomQuestion != null)
            {
                return randomQuestion.Count;
            }
            return 0;
        }
    }

    public int CorrectAnswers
    {
        get
        {
            return correctAnswer;
        }
    }

    public double CorrectPercentage
    {
        get
        {
            if (TotalQuestions > 0)
            {
                return (double)correctAnswer / TotalQuestions * 100;
            }
            else
            {
                return 0;
            }
        }
    }

    public Question CurrentQuestion
    {
        get
        {
            if (Question < TotalQuestions)
            {
                return randomQuestion[Question];
            }
            return null;
        }
    }

    public void StartQuiz(Quiz quiz)
    {
        currentQuiz = quiz;
        correctAnswer = 0;
        Question = 0;

        randomQuestion = new List<Question>(currentQuiz.Questions);


        Random rng = new Random();
        int n = randomQuestion.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            Question value = randomQuestion[k];
            randomQuestion[k] = randomQuestion[n];
            randomQuestion[n] = value;
        }
    }

    public bool SubmitAnswer(int selectedOptionIndex)
    {
        if (CurrentQuestion == null) return false;

        bool isCorrect = CurrentQuestion.correctAnswer == selectedOptionIndex;
        if (isCorrect) correctAnswer++;

        Question++;
        return isCorrect;
    }

    public bool IsQuizDone()
    {
        return Question >= TotalQuestions;
    }
}