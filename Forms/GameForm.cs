using MillionaireGame.Models;
using MillionaireGame.Services;

namespace MillionaireGame.Forms;

public partial class GameForm : Form
{
    private static List<Question> _questions = QuestionService.GetQuestions();
    private Question _question = _questions.FirstOrDefault();
    
    public GameForm()
    {
        InitializeComponent();
    }

    private void GameForm_Load(object sender, EventArgs e)
    {
        label_Question.Text = _question.Text;
        button_Answer_A.Text = "A: " + _question.Answers[0].Text;
        button_Answer_B.Text = "B: " + _question.Answers[1].Text;
        button_Answer_C.Text = "C: " + _question.Answers[2].Text;
        button_Answer_D.Text = "D: " + _question.Answers[3].Text;
    }

    private void button_Answer_A_Click(object sender, EventArgs e) => AnswerHandler(0);
    private void button_Answer_B_Click(object sender, EventArgs e) => AnswerHandler(1);
    private void button_Answer_C_Click(object sender, EventArgs e) => AnswerHandler(2);
    private void button_Answer_D_Click(object sender, EventArgs e) => AnswerHandler(3);

    /// <summary>
    /// Обрабатывает выбранный вариант ответа.
    /// </summary>
    /// <param name="answerNumber">Номер выбранного варианта ответа.</param>
    private void AnswerHandler(int answerNumber)
    {
        Button[] buttons = {button_Answer_A, button_Answer_B, button_Answer_C, button_Answer_D};
        if (_question.Answers[answerNumber].IsCorrect) buttons[answerNumber].BackColor = Color.Green;
        else
        {
            buttons[answerNumber].BackColor = Color.Red;
            for(int i=0;i<4;i++) 
                if(_question.Answers[i].IsCorrect) buttons[i].BackColor = Color.Green;
        }
    }
}