// QuizManager.cs
// ده المدير الرئيسي للعبة - بيتحكم في كل حاجة

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    [Header("=== شاشة السؤال ===")]
    public TextMeshProUGUI questionText;        // النص اللي بيظهر الكلمة العربية
    public Button[] answerButtons;              // الـ 4 أزرار للإجابات
    public TextMeshProUGUI[] answerTexts;       // نص كل زرار

    [Header("=== شاشة الـ Score ===")]
    public TextMeshProUGUI scoreText;           // عداد النقاط
    public TextMeshProUGUI questionCounterText; // مثلاً: سؤال 3 من 10

    [Header("=== شاشة النتيجة ===")]
    public GameObject resultPanel;             // اللوحة اللي بتظهر في الآخر
    public TextMeshProUGUI finalScoreText;      // النتيجة النهائية
    public TextMeshProUGUI resultMessageText;   // رسالة "برافو" أو "حاول تاني"

    [Header("=== ألوان الإجابة ===")]
    public Color correctColor = new Color(0.2f, 0.8f, 0.2f);   // أخضر = صح
    public Color wrongColor = new Color(0.9f, 0.2f, 0.2f);      // أحمر = غلط
    public Color normalColor = new Color(0.2f, 0.5f, 0.9f);     // أزرق = عادي

    // ===== متغيرات داخلية =====
    private List<Question> allQuestions;
    private List<Question> shuffledQuestions;
    private int currentQuestionIndex = 0;
    private int score = 0;
    private int totalQuestions = 10;  // عدد الأسئلة في كل لعبة
    private bool canAnswer = true;    // منع الضغط مرتين

    void Start()
    {
        allQuestions = QuestionData.GetAllQuestions();
        StartGame();
    }

    // ===== بداية اللعبة =====
    void StartGame()
    {
        score = 0;
        currentQuestionIndex = 0;
        canAnswer = true;

        // خلط الأسئلة عشوائياً
        shuffledQuestions = new List<Question>(allQuestions);
        ShuffleList(shuffledQuestions);

        // لو الأسئلة أكتر من المطلوب، خد بس totalQuestions
        if (shuffledQuestions.Count > totalQuestions)
            shuffledQuestions = shuffledQuestions.GetRange(0, totalQuestions);

        resultPanel.SetActive(false);
        UpdateScoreUI();
        ShowQuestion();
    }

    // ===== عرض السؤال =====
    void ShowQuestion()
    {
        if (currentQuestionIndex >= shuffledQuestions.Count)
        {
            ShowResults();
            return;
        }

        canAnswer = true;
        Question current = shuffledQuestions[currentQuestionIndex];

        // عرض الكلمة العربية
        questionText.text = current.arabicWord;

        // تحضير الإجابات الـ 4
        List<string> answers = new List<string>();
        answers.Add(current.correctAnswer);
        answers.AddRange(current.wrongAnswers);
        ShuffleList(answers);

        // حط الإجابات على الأزرار
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerTexts[i].text = answers[i];
            answerButtons[i].image.color = normalColor;
            answerButtons[i].interactable = true;

            // حفظ الإجابة في كل زرار
            string answer = answers[i];
            string correct = current.correctAnswer;
            int buttonIndex = i;

            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => OnAnswerSelected(answer, correct, buttonIndex, answers));
        }

        UpdateScoreUI();
    }

    // ===== لما الاعب يضغط على إجابة =====
    void OnAnswerSelected(string selected, string correct, int buttonIndex, List<string> allAnswers)
    {
        if (!canAnswer) return;
        canAnswer = false;

        // لو الإجابة صح
        if (selected == correct)
        {
            score++;
            answerButtons[buttonIndex].image.color = correctColor;
        }
        else
        {
            // لون الإجابة الغلط بالأحمر
            answerButtons[buttonIndex].image.color = wrongColor;

            // ورّي الإجابة الصح بالأخضر
            for (int i = 0; i < answerTexts.Length; i++)
            {
                if (answerTexts[i].text == correct)
                    answerButtons[i].image.color = correctColor;
            }
        }

        // وقّف كل الأزرار
        foreach (var btn in answerButtons)
            btn.interactable = false;

        UpdateScoreUI();

        // انتظر ثانيتين وروح للسؤال الجاي
        StartCoroutine(NextQuestionDelay());
    }

    IEnumerator NextQuestionDelay()
    {
        yield return new WaitForSeconds(1.5f);
        currentQuestionIndex++;
        ShowQuestion();
    }

    // ===== عرض النتيجة النهائية =====
    void ShowResults()
    {
        resultPanel.SetActive(true);
        finalScoreText.text = score + " / " + shuffledQuestions.Count;

        float percentage = (float)score / shuffledQuestions.Count * 100;

        if (percentage >= 80)
            resultMessageText.text = "🎉 Excellent ! ممتاز يا بطل!";
        else if (percentage >= 60)
            resultMessageText.text = "👍 Bien ! كويس جداً!";
        else if (percentage >= 40)
            resultMessageText.text = "😊 Pas mal ! مش بطال!";
        else
            resultMessageText.text = "💪 Continue ! حاول تاني!";
    }

    // ===== زرار العب تاني =====
    public void RestartGame()
    {
        StartGame();
    }

    // ===== تحديث الـ Score على الشاشة =====
    void UpdateScoreUI()
    {
        scoreText.text = "النقاط: " + score;
        questionCounterText.text = "سؤال " + (currentQuestionIndex + 1) + " من " + shuffledQuestions.Count;
    }

    // ===== خلط القائمة عشوائياً =====
    void ShuffleList<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }
}
