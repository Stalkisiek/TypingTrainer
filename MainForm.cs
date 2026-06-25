using System.Diagnostics;

namespace TypingTrainer;

public sealed class MainForm : Form
{
    private readonly TypingProgress _progress;
    private readonly ProgressRepository _repository;
    private readonly SentenceProvider _sentenceProvider;
    private readonly Stopwatch _stopwatch = new();
    private int _mistakesInCurrentSentence;
    private string _previousInput = string.Empty;

    private readonly RichTextBox _sentenceBox;
    private readonly TextBox _inputBox;
    private readonly Label _statusLabel;
    private readonly Label _summaryLabel;
    private readonly Button _newSentenceButton;
    private readonly Button  _resetButton;
    private readonly Button _testOnlyButton;

    public MainForm(TypingProgress progress, ProgressRepository repository, SentenceProvider sentenceProvider)
    {
        _progress = progress;
        _repository = repository;
        _sentenceProvider = sentenceProvider;

        Text = "Typing Trainer";
        Width = 760;
        Height = 380;
        StartPosition = FormStartPosition.CenterScreen;

        var titleLabel = new Label
        {
            Left = 20,
            Top = 20,
            Width = 700,
            Height = 30,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Text = "Program do nauki pisania"
        };

        _sentenceBox = new RichTextBox
        {
            Left = 20,
            Top = 70,
            Width = 700,
            Height = 55,
            Font = new Font("Segoe UI", 11),
            ReadOnly = true,
            Multiline = true,
            ScrollBars = RichTextBoxScrollBars.None,
            TabStop = false
        };

        _inputBox = new TextBox
        {
            Left = 20,
            Top = 140,
            Width = 700,
            Font = new Font("Segoe UI", 11)
        };

        _statusLabel = new Label
        {
            Left = 20,
            Top = 180,
            Width = 700,
            Height = 30,
            Font = new Font("Segoe UI", 10)
        };

        _summaryLabel = new Label
        {
            Left = 20,
            Top = 220,
            Width = 700,
            Height = 60,
            Font = new Font("Segoe UI", 10)
        };

        _newSentenceButton = new Button
        {
            Left = 20,
            Top = 290,
            Width = 200,
            Height = 35,
            Text = "Nowe zdanie"
        };

        _resetButton = new Button
        {
            Left = 280,
            Top = 290,
            Width = 100,
            Height = 35,
            Text = "Reset"
        };

        _testOnlyButton = new Button
        {
            Left = 400,
            Top = 290,
            Width = 100,
            Height = 35,
            Text = "Test"
        };

        Controls.Add(titleLabel);
        Controls.Add(_sentenceBox);
        Controls.Add(_inputBox);
        Controls.Add(_statusLabel);
        Controls.Add(_summaryLabel);
        Controls.Add(_newSentenceButton);
        Controls.Add(_resetButton);
        Controls.Add(_testOnlyButton);
        
        _inputBox.TextChanged += OnInputChanged;
        _newSentenceButton.Click += OnNewSentenceClicked;
        FormClosing += OnFormClosing;
        _resetButton.Click += ResetStats;
        _testOnlyButton.Click += TestSetButton;
        
        sentenceProvider.InitializeSentences(30);
        InitializeState();
    }

    private void InitializeState()
    {
        if (string.IsNullOrWhiteSpace(_progress.CurrentSentence))
        {
            _progress.CurrentSentence = _sentenceProvider.GetRandomSentence();
            _progress.CurrentInput = string.Empty;
        }

        _inputBox.Text = _progress.CurrentInput;
        _inputBox.SelectionStart = _inputBox.Text.Length;
        _previousInput = _inputBox.Text;
        UpdateSentenceHighlight();

        if (_inputBox.Text.Length > 0)
        {
            _stopwatch.Start();
        }

        UpdateStatus();
        UpdateSummary();
    }

    private void OnInputChanged(object? sender, EventArgs e)
    {
        _progress.CurrentInput = _inputBox.Text;
        CountNewMistakes(_inputBox.Text);
        _previousInput = _inputBox.Text;
        UpdateSentenceHighlight();

        if (!_stopwatch.IsRunning && _inputBox.Text.Length > 0)
        {
            _stopwatch.Restart();
        }

        UpdateStatus();

        if (_inputBox.Text == _progress.CurrentSentence)
        {
            CompleteSentence();
        }

        _repository.Save(_progress);
    }

    private void CompleteSentence()
    {
        if (!_stopwatch.IsRunning)
        {
            _stopwatch.Start();
        }

        _stopwatch.Stop();

        var elapsedMinutes = _stopwatch.Elapsed.TotalMinutes;
        var wpm = elapsedMinutes > 0
            ? (_progress.CurrentSentence.Length / 5.0) / elapsedMinutes
            : 0;

        _progress.CompletedSentences++;
        _progress.TotalCharsTyped += _progress.CurrentSentence.Length;
        _progress.TotalErrors += _mistakesInCurrentSentence;
        _progress.BestWpm = Math.Max(_progress.BestWpm, wpm);
        _progress.CurrentSentence = _sentenceProvider.GetRandomSentence();
        _progress.CurrentInput = string.Empty;
        _previousInput = string.Empty;

        _inputBox.Text = string.Empty;
        UpdateSentenceHighlight();

        _statusLabel.Text = $"BOstatni wynik: {wpm:F1} WPM, bledy: {_mistakesInCurrentSentence}";
        UpdateSummary();
        _repository.Save(_progress);

        _mistakesInCurrentSentence = 0;
        _stopwatch.Reset();
    }

    private void OnNewSentenceClicked(object? sender, EventArgs e)
    {
        _progress.CurrentSentence = _sentenceProvider.GetRandomSentence();
        _progress.CurrentInput = string.Empty;
        _previousInput = string.Empty;
        _mistakesInCurrentSentence = 0;
        _inputBox.Text = string.Empty;
        UpdateSentenceHighlight();
        _statusLabel.Text = "Nowe zdanie wygenerowane.";
        _stopwatch.Reset();
        _repository.Save(_progress);
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        _progress.CurrentInput = _inputBox.Text;
        _repository.Save(_progress);
    }

    private void UpdateStatus()
    {
        _statusLabel.Text = $"Bledy w aktualnym zdaniu: {_mistakesInCurrentSentence}";
    }

    private void UpdateSummary()
    {
        var accuracy = _progress.TotalCharsTyped == 0
            ? 100
            : Math.Max(0, 100 - (_progress.TotalErrors * 100.0 / _progress.TotalCharsTyped));

        _summaryLabel.Text =
            $"Ukonczone zdania: {_progress.CompletedSentences}   Najlepsze WPM: {_progress.BestWpm:F1}\n" +
            $"Laczna liczba znakow: {_progress.TotalCharsTyped}   Dokladnosc: {accuracy:F1}%";
    }

    private void CountNewMistakes(string input)
    {
        if (input.Length <= _previousInput.Length)
        {
            return;
        }

        for (var i = _previousInput.Length; i < input.Length; i++)
        {
            if (i >= _progress.CurrentSentence.Length || input[i] != _progress.CurrentSentence[i])
            {
                _mistakesInCurrentSentence++;
            }
        }
    }

    private void UpdateSentenceHighlight()
    {
        var sentence = _progress.CurrentSentence;
        var input = _inputBox.Text;
        _sentenceBox.Text = sentence;

        _sentenceBox.SelectAll();
        _sentenceBox.SelectionColor = Color.DimGray;
        _sentenceBox.SelectionBackColor = Color.White;

        var typedLength = Math.Min(input.Length, sentence.Length);

        for (var i = 0; i < typedLength; i++)
        {
            _sentenceBox.Select(i, 1);
            _sentenceBox.SelectionColor = input[i] == sentence[i] ? Color.ForestGreen : Color.IndianRed;
        }

        if (typedLength < sentence.Length)
        {
            _sentenceBox.Select(typedLength, 1);
            _sentenceBox.SelectionColor = Color.Black;
            _sentenceBox.SelectionBackColor = Color.Khaki;
        }

        _sentenceBox.Select(0, 0);
        _sentenceBox.SelectionColor = Color.Black;
        _sentenceBox.SelectionBackColor = Color.White;
    }

    private void ResetStats(object? sender, EventArgs e)
    {
        _repository.Reset();
        _progress.CompletedSentences = 0;
        _progress.TotalCharsTyped = 0;
        _progress.TotalErrors = 0;
        _progress.BestWpm = 0;
        _progress.CurrentSentence = _sentenceProvider.GetRandomSentence();
        _progress.CurrentInput = string.Empty;
        _previousInput = string.Empty;
        _mistakesInCurrentSentence = 0;
        _inputBox.Text = string.Empty;
        _stopwatch.Reset();
        UpdateSentenceHighlight();
        _statusLabel.Text = "Postep zostal zresetowany.";
        UpdateSummary();
        _repository.Save(_progress);
    }

    private void TestSetButton(object? sender, EventArgs e)
    {
        _sentenceProvider.TestSentences();
        _progress.CurrentSentence = _sentenceProvider.GetRandomSentence();
        _progress.CurrentInput = string.Empty;
        _previousInput = string.Empty;
        _mistakesInCurrentSentence = 0;
        _inputBox.Text = string.Empty;
        UpdateSentenceHighlight();
    }
}

