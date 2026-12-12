using System.Drawing.Drawing2D;
using MillionaireGame.Models; 
using MillionaireGame.Services;
using NAudio.Wave;

namespace MillionaireGame.Forms;

/// <summary>
/// Форма игрового процесса «Кто хочет стать миллионером?».
/// </summary>
public partial class GameForm : Form
{
    private static List<Question> Questions = [];
    private Question _question;
    private int _counter;
    private readonly Size _originalFormSize;
    private readonly Dictionary<Control, Rectangle> _originalControlsBounds = new();
    private readonly string[] _prizeLadder = ["1000", "3000", "5000", "10.000", "15.000", "30.000", "40.000",
        "60.000", "80.000", "100.000", "200.000", "400.000", "800.000", "1.500.000", "3.000.000"];

    private readonly List<Label> _prizeLabels;
    private readonly List<Control> _gameControls;
    private readonly List<Control> _gameOverControls;
    private readonly List<Control> _helpButtons;
    private bool _isFiftyFiftyAvailable = true;
    private bool _isAudienceAvailable = true;
    private bool _isCallFriendAvailable = true;
    
    /// <summary>
    /// Инициализирует новую игровую форму с указанным файлом вопросов.
    /// </summary>
    /// <param name="json">Путь к JSON-файлу с вопросами.</param>
    public GameForm(string json)
    {
        InitializeComponent();
        Questions = QuestionService.GetQuestions(json)
            .OrderBy(_ => Random.Shared.Next())
            .GroupBy(x => x.Level)
            .Select(x => x.First())
            .OrderBy(x => x.Level).ToList();
        StartPosition = FormStartPosition.CenterScreen;
        _originalFormSize = Size;
        _gameControls = [label_Question, button_Answer_A, button_Answer_B, button_Answer_C, button_Answer_D,
        button_Take_Money, button_FiftyFifty, button_Audience, button_CallFriend];
        _prizeLabels = [label_Prize_Level1, label_Prize_Level2, label_Prize_Level3, label_Prize_Level4,
            label_Prize_Level5, label_Prize_Level6, label_Prize_Level7, label_Prize_Level8, 
            label_Prize_Level9, label_Prize_Level10, label_Prize_Level11, label_Prize_Level12,
            label_Prize_Level13, label_Prize_Level14, label_Prize_Level15];
        _helpButtons = [button_FiftyFifty, button_Audience, button_CallFriend];
        _gameOverControls = [label_Winnings];
        FormScaler.MakeHelpControlsHexagon(3, 4, _helpButtons);
        foreach (Control control in Controls) { _originalControlsBounds.Add(control, control.Bounds); }
        foreach (Control control in _gameOverControls) { control.Visible = false; }
    }

    /// <summary>
    /// Обрабатывает загрузку игровой формы.
    /// </summary>
    private void GameForm_Load(object sender, EventArgs e) => LoadNextQuestion();

    /// <summary>
    /// Обрабатывает выбор ответа A.
    /// </summary>
    private void button_Answer_A_Click(object sender, EventArgs e) => AnswerHandler(0);
    
    /// <summary>
    /// Обрабатывает выбор ответа B.
    /// </summary>
    private void button_Answer_B_Click(object sender, EventArgs e) => AnswerHandler(1);
    
    /// <summary>
    /// Обрабатывает выбор ответа C.
    /// </summary>
    private void button_Answer_C_Click(object sender, EventArgs e) => AnswerHandler(2);
    
    /// <summary>
    /// Обрабатывает выбор ответа D.
    /// </summary>
    private void button_Answer_D_Click(object sender, EventArgs e) => AnswerHandler(3);
    
    /// <summary>
    /// Обрабатывает нажатие кнопки отказа от дальнейшей игры.
    /// </summary>
    private void button_Take_Money_Click(object sender, EventArgs e) => ShowGameOverForm(true);
    
    /// <summary>
    /// Активирует подсказку «50 на 50».
    /// </summary>
    private void button_FiftyFifty_Click(object sender, EventArgs e)
    {
        if (!_isFiftyFiftyAvailable) return;
        var counter = 0;
        PlaySound("Sounds/Help_Button_FiftyFifty.mp3");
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
    
    /// <summary>
    /// Активирует подсказку «Помощь зала».
    /// </summary>
    private void button_Audience_Click(object sender, EventArgs e)
    {
        if (!_isAudienceAvailable) return;
        _isAudienceAvailable = false;
    }
    
    /// <summary>
    /// Активирует подсказку «Звонок другу».
    /// </summary>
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
            await Task.Delay(500);
            PlaySound("Sounds/Correct_Answer.mp3");
            
            if (Questions.Count != 0) LoadNextQuestion();
            else
            {
                ShowGameOverForm(false, true);
                PlaySound("Sounds/Applause.mp3");
            } 
        }
        else
        {
            buttons[answerNumber].BackColor = Color.Red;
            await Task.Delay(500);
            PlaySound("Sounds/Wrong_Answer.mp3");
            for(int i=0;i<4;i++)
                if(_question.Answers[i].IsCorrect) buttons[i].BackColor = Color.Green;
            await Task.Delay(2000);
            ShowGameOverForm(false);
        }
    }

    /// <summary>
    /// Отображает форму завершения игры с учётом её результата.
    /// </summary>
    /// <param name="wantsToTakeMoney">Указывает, решил ли игрок забрать выигрыш.</param>
    /// <param name="hasWonGame">Указывает, выиграл ли игрок игру полностью.</param>
    private void ShowGameOverForm(bool wantsToTakeMoney, bool hasWonGame = false)
    {
        var prize = DeterminePrize(wantsToTakeMoney, hasWonGame);
        UpdatePrizeLadderAfterGame(wantsToTakeMoney, hasWonGame);
        foreach (Control control in _gameControls) { control.Visible = false; }
        foreach (Control control in _gameOverControls) { control.Visible = true; }
        
        label_Winnings.Text = "Вы выиграли " + prize + " руб.!";
    }

    /// <summary>
    /// Определяет сумму выигрыша в зависимости от результата игры.
    /// </summary>
    /// <param name="wantsToTakeMoney">Указывает, решил ли игрок забрать выигрыш.</param>
    /// <param name="hasWonGame">Указывает, выиграл ли игрок игру полностью.</param>
    /// <returns>Сумма выигрыша.</returns>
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
    private async void LoadNextQuestion()
    {
        _counter++;
        _question = Questions.FirstOrDefault();
        await UpdatePrizeLadderAppearance();
        switch (_question.Level)
        {
            case 2:
                button_Take_Money.Visible = true;
                break;
            case 15:
                _isFiftyFiftyAvailable = false;
                _isAudienceAvailable = false;
                _isCallFriendAvailable = false;
                break;
        }
        foreach (var button in  _helpButtons)
        {
            button.Invalidate();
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
        FormScaler.AdjustFontSize(this);
    }

    /// <summary>
    /// Обновляет оформление лестницы выигрышей с анимацией текущего уровня.
    /// </summary>
    private async Task UpdatePrizeLadderAppearance()
    {
        Color originalColor = Color.FromArgb(0, 0, 64);
        Color goldColor = Color.Goldenrod;
        if (_question.Level != 1)
        {
            for (int i = 0; i < 3; i++)
            {
                _prizeLabels[_question.Level - 2].BackColor = goldColor;
                await Task.Delay(300);
                _prizeLabels[_question.Level-2].BackColor = originalColor;
                await Task.Delay(300);
            }
        }
        if (_question.Level is 6 or 11) _prizeLabels[_question.Level - 2].ForeColor = Color.Goldenrod;
        _prizeLabels[_question.Level - 1].BackColor = goldColor;
        if (_question.Level is 5 or 10 or 15) _prizeLabels[_question.Level - 1].ForeColor = Color.White;
    }
    
    /// <summary>
    /// Обновляет оформление лестницы выигрышей после завершения игры.
    /// </summary>
    /// <param name="wantsToTakeMoney">Указывает, решил ли игрок забрать выигрыш.</param>
    /// <param name="hasWonGame">Указывает, выиграл ли игрок игру полностью.</param>
    private void UpdatePrizeLadderAfterGame(bool wantsToTakeMoney, bool hasWonGame = false)
    {
        Color originalColor = Color.FromArgb(0, 0, 64);
        Color goldColor = Color.Goldenrod;
        if (hasWonGame) return;
        _prizeLabels[_question.Level-1].BackColor = originalColor;
        if (wantsToTakeMoney)
        {
            _prizeLabels[_question.Level-2].BackColor = goldColor;
            if (_question.Level - 2 is 5 or 10 or 15) _prizeLabels[_question.Level - 2].ForeColor = Color.White;
            return;
        }
        switch (_question.Level)
        {
            case <= 10 and > 5:
                _prizeLabels[4].BackColor = goldColor;
                _prizeLabels[4].ForeColor = Color.White;;
                break;
            case > 10:
                _prizeLabels[9].BackColor = goldColor;
                _prizeLabels[9].ForeColor = Color.White;;
                break;
        }
    }
    
    /// <summary>
    /// Обрабатывает изменение размера игровой формы.
    /// </summary>
    private void GameForm_Resize(object sender, EventArgs e)
    {
        FormScaler.ResizeForm(this, _originalFormSize, _originalControlsBounds);
        List<Control> controls = [button_FiftyFifty, button_Audience, button_CallFriend];
        FormScaler.MakeHelpControlsHexagon(3, 4, controls);
    }

    /// <summary>
    /// Отрисовывает оформление кнопки подсказки.
    /// </summary>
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

        if ((button != button_FiftyFifty || _isFiftyFiftyAvailable) &&
            (button != button_Audience || _isAudienceAvailable) &&
            (button != button_CallFriend || _isCallFriendAvailable)) return;
        using Pen pen2 = new Pen(Color.Gold, 4);
        e.Graphics.DrawLine(pen, 0, 0, button.Width, button.Height);
        button.Cursor = Cursors.No;
    }

    /// <summary>
    /// Отрисовывает рамку панели лестницы выигрышей.
    /// </summary>
    private void panel_Prizes_Paint(object sender, PaintEventArgs e)
    {
        using Pen pen = new Pen(Color.Gold, 3);
        e.Graphics.DrawRectangle(pen, 2, 2,
            panel_Prizes.Width - 5, panel_Prizes.Height - 5);
    }
    
    /// <summary>
    /// Воспроизводит звуковой файл.
    /// </summary>
    /// <param name="filePath">Путь к звуковому файлу.</param>
    private void PlaySound(string filePath)
    {
        using var audioFile = new AudioFileReader(filePath);
        using var outputDevice = new WaveOutEvent();

        outputDevice.Init(audioFile);
        outputDevice.Play();

        while (outputDevice.PlaybackState == PlaybackState.Playing)
        {
            Thread.Sleep(100);
        }
    }
}