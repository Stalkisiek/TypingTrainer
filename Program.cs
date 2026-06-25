using System.Windows.Forms;

namespace TypingTrainer;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var sentenceProvider = new SentenceProvider();
        var repository = new ProgressRepository();
        var progress = repository.Load();
        Application.Run(new MainForm(progress, repository, sentenceProvider));
    }
}
