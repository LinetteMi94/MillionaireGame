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

    private void button_Answer_A_Click(object sender, EventArgs e)
    {
        if (_question.Answers[0].IsCorrect) button_Answer_A.BackColor = Color.Green;
        else
        {
            button_Answer_A.BackColor = Color.Red;
            if(_question.Answers[1].IsCorrect) button_Answer_B.BackColor = Color.Green;
            if(_question.Answers[2].IsCorrect) button_Answer_C.BackColor = Color.Green;
            if(_question.Answers[3].IsCorrect) button_Answer_D.BackColor = Color.Green;
        }
    }

    private void button_Answer_B_Click(object sender, EventArgs e)
    {
        if (_question.Answers[1].IsCorrect) button_Answer_B.BackColor = Color.Green;
        else
        {
            button_Answer_B.BackColor = Color.Red;
            if(_question.Answers[0].IsCorrect) button_Answer_A.BackColor = Color.Green;
            if(_question.Answers[2].IsCorrect) button_Answer_C.BackColor = Color.Green;
            if(_question.Answers[3].IsCorrect) button_Answer_D.BackColor = Color.Green;
        }
    }

    private void button_Answer_C_Click(object sender, EventArgs e)
    {
        if (_question.Answers[2].IsCorrect) button_Answer_C.BackColor = Color.Green;
        else
        {
            button_Answer_C.BackColor = Color.Red;
            if(_question.Answers[1].IsCorrect) button_Answer_B.BackColor = Color.Green;
            if(_question.Answers[0].IsCorrect) button_Answer_A.BackColor = Color.Green;
            if(_question.Answers[3].IsCorrect) button_Answer_D.BackColor = Color.Green;
        }
    }

    private void button_Answer_D_Click(object sender, EventArgs e)
    {
        if (_question.Answers[3].IsCorrect) button_Answer_D.BackColor = Color.Green;
        else
        {
            button_Answer_D.BackColor = Color.Red;
            if(_question.Answers[1].IsCorrect) button_Answer_B.BackColor = Color.Green;
            if(_question.Answers[2].IsCorrect) button_Answer_C.BackColor = Color.Green;
            if(_question.Answers[0].IsCorrect) button_Answer_A.BackColor = Color.Green;
        }
    }
}