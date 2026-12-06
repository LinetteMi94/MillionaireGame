using System.Drawing.Drawing2D;
using MillionaireGame.Models;
using MillionaireGame.Services;

namespace MillionaireGame.Forms;

public partial class GameForm : Form
{
    private static readonly List<Question> Questions = QuestionService.GetQuestions()
                        .OrderBy(_ => Random.Shared.Next())
                        .GroupBy(x => x.Level)
                        .Select(x => x.First())
                        .OrderBy(x => x.Level).ToList();
    private Question _question;
    private int _counter = 0;
    private readonly Size _originalFormSize;
    private float _scaleX;
    private float _scaleY;
    private readonly Dictionary<Control, Rectangle> _originalControlsBounds = new();
    private readonly string[] _prizeLadder = ["500", "1000", "2000", "3000", "5000", "10.000", "15.000", "25.000", 
        "50.000", "100.000", "200.000", "400.000", "800.000", "1.500.000", "3.000.000"]; 
    private readonly List<Control> _gameControls;
    private readonly List<Control> _gameOverControls;
    private bool _isFiftyFiftyAvailable = true;
    private bool _isAudienceAvailable = true;
    private bool _isCallFriendAvailable = true;
    
    public GameForm()
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        _originalFormSize = Size;
        _gameControls = [label_Question, button_Answer_A, button_Answer_B, button_Answer_C, button_Answer_D,
        button_Take_Money, button_FiftyFifty, button_Audience, button_CallFriend];
        _gameOverControls = [label_Winnings];
        MakeHelpButtonsHexagon();
        foreach (Control control in Controls) { _originalControlsBounds.Add(control, control.Bounds); }
        foreach (Control control in _gameOverControls) { control.Visible = false; }
    }

    private void GameForm_Load(object sender, EventArgs e) => LoadNextQuestion();

    private void button_Answer_A_Click(object sender, EventArgs e) => AnswerHandler(0);
    private void button_Answer_B_Click(object sender, EventArgs e) => AnswerHandler(1);
    private void button_Answer_C_Click(object sender, EventArgs e) => AnswerHandler(2);
    private void button_Answer_D_Click(object sender, EventArgs e) => AnswerHandler(3);
    private void button_Take_Money_Click(object sender, EventArgs e) => ShowGameOverForm(true);
    private void button_FiftyFifty_Click(object sender, EventArgs e)
    {
        if (!_isFiftyFiftyAvailable) return;
        var counter = 0;
        while (true)
        {
            Answer randomAnswer = _question.Answers[new Random().Next(0, 4)];
            if (randomAnswer.Text != " " && !randomAnswer.IsCorrect) 
            {
                counter++;
                var index = _question.Answers.IndexOf(randomAnswer);
                _question.Answers[index].Text = " ";
                switch (index)
                {
                    case 0:
                        button_Answer_A.Text = " ";
                        break;
                    case 1:
                        button_Answer_B.Text = " ";
                        break;
                    case 2:
                        button_Answer_C.Text = " ";
                        break;
                    case 3:
                        button_Answer_D.Text = " ";
                        break;
                }
            }
            if (counter == 2) break;
        }

        _isFiftyFiftyAvailable = false;
    }
    private void button_Audience_Click(object sender, EventArgs e)
    {
        if (!_isAudienceAvailable) return;
        _isAudienceAvailable = false;
    }
    private void button_CallFriend_Click(object sender, EventArgs e)
    {
        if (!_isCallFriendAvailable) return;
        _isCallFriendAvailable = false;
    }

    /// <summary>
    /// Обрабатывает выбранный вариант ответа.
    /// </summary>
    /// <param name="answerNumber">Номер выбранного варианта ответа.</param>
    private async void AnswerHandler(int answerNumber)
    {
        Button[] buttons = [button_Answer_A, button_Answer_B, button_Answer_C, button_Answer_D];
        if (_question.Answers[answerNumber].IsCorrect)
        {
            
            buttons[answerNumber].BackColor = Color.Green;
            await Task.Delay(1000);
            if (Questions.Count != 0) LoadNextQuestion();
            else ShowGameOverForm(false, true); 
        }
        else
        {
            buttons[answerNumber].BackColor = Color.Red;
            for(int i=0;i<4;i++)
                if(_question.Answers[i].IsCorrect) buttons[i].BackColor = Color.Green;
            await Task.Delay(3000);
            ShowGameOverForm(false);
        }
    }

    private void ShowGameOverForm(bool wantsToTakeMoney, bool hasWonGame = false)
    {
        var prize = DeterminePrize(wantsToTakeMoney, hasWonGame);

        foreach (Control control in _gameControls) { control.Visible = false; }
        foreach (Control control in _gameOverControls) { control.Visible = true; }
        
        label_Winnings.Text = "Вы выиграли " + prize + " руб.!";
    }

    private string DeterminePrize(bool wantsToTakeMoney, bool hasWonGame = false)
    {
        if (wantsToTakeMoney) return _prizeLadder[_question.Level-2];
        if (hasWonGame) return _prizeLadder[_question.Level-1];
        return _question.Level switch
        {
            <= 5 => "0",
            <= 10 => _prizeLadder[4],
            _ => _prizeLadder[9]
        };
    }
    
    /// <summary>
    /// Загружает следующий вопрос.
    /// </summary>
    private void LoadNextQuestion()
    {
        _counter++;
        _question = Questions.FirstOrDefault();
        if (_question.Level == 2) button_Take_Money.Visible = true;
        if (_question.Level == 15)
        {
            _isFiftyFiftyAvailable = false;
            _isAudienceAvailable = false;
            _isCallFriendAvailable = false;
        }
        _question.Answers = _question.Answers.OrderBy(_ => Random.Shared.Next()).ToList();
        Questions.RemoveAt(0);
        button_Answer_A.BackColor = Color.FromArgb(0, 0, 64);
        button_Answer_B.BackColor = Color.FromArgb(0, 0, 64);
        button_Answer_C.BackColor = Color.FromArgb(0, 0, 64);
        button_Answer_D.BackColor = Color.FromArgb(0, 0, 64);
        button_Answer_A.Text = "A: " + _question.Answers[0].Text;
        button_Answer_B.Text = "B: " + _question.Answers[1].Text;
        button_Answer_C.Text = "C: " + _question.Answers[2].Text;
        button_Answer_D.Text = "D: " + _question.Answers[3].Text;
        label_Question.Text = _counter + ". " + _question.Text;
        AdjustFontSize();
    }
    
    private void AdjustFontSize()
    {
        foreach (Control control in Controls)
        {
            control.Font = control is Label ? new Font(control.Font.FontFamily, 22) 
                : new Font(control.Font.FontFamily, 15);
            while (TextRenderer.MeasureText(control.Text, control.Font, 
                       control.ClientSize, TextFormatFlags.WordBreak).Width >= control.ClientSize.Width ||
                   TextRenderer.MeasureText(control.Text, control.Font, 
                       control.ClientSize, TextFormatFlags.WordBreak).Height >= control.ClientSize.Height)
            {
                control.Font = new Font(control.Font.FontFamily, control.Font.Size - 2);
            }
        }
    }

    private void GameForm_Resize(object sender, EventArgs e)
    {
        _scaleX = Width*1f/_originalFormSize.Width;
        _scaleY = Height*1f/_originalFormSize.Height;
        foreach (Control control in Controls)
        {
            Rectangle originalBounds = _originalControlsBounds[control];
            originalBounds.X = (int)(originalBounds.X * _scaleX);
            originalBounds.Y = (int)(originalBounds.Y * _scaleY);
            originalBounds.Width = (int)(originalBounds.Width * _scaleX);
            originalBounds.Height = (int)(originalBounds.Height * _scaleY);
            control.Bounds = originalBounds;
        }
    }
    
    private void MakeHelpButtonsHexagon()
    {
        List<Button> buttons = [button_FiftyFifty, button_Audience, button_CallFriend];
        foreach (Button button in buttons)
        {
            Point[] points =
            {
                new (button.Width / 4, 0),
                new (button.Width * 3 / 4, 0),
                new (button.Width, button.Height / 2),
                new (button.Width * 3 / 4, button.Height),
                new (button.Width / 4, button.Height),
                new (0, button.Height / 2)
            };
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(points);
            button.Region = new Region(path);
        }
    }

    private void button_Help_Paint(object sender, PaintEventArgs e)
    {
        Button button = (Button)sender;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Point[] points =
        [
            new (button.Width / 4, 1),
            new (button.Width * 3 / 4, 1),
            new (button.Width - 1, button.Height / 2),
            new (button.Width * 3 / 4, button.Height - 1),
            new (button.Width / 4, button.Height - 1),
            new (1, button.Height / 2)
        ];
        using Pen pen = new Pen(Color.Gold, 4);
        e.Graphics.DrawPolygon(pen, points);
        
        if ((button == button_FiftyFifty && !_isFiftyFiftyAvailable) ||
            (button == button_Audience && !_isAudienceAvailable)||
            (button == button_CallFriend && !_isCallFriendAvailable))
        {
            using Pen pen2 = new Pen(Color.Gold, 4);
            e.Graphics.DrawLine(pen, 0, 0, button.Width, button.Height);
        }
    }
}