using System.Text.Json.Nodes;

namespace TypingTrainer;

public sealed class SentenceProvider
{
    static readonly HttpClient client = new HttpClient();
    private readonly List<string> _sentences = new()
    {
        "test",
    };

    private readonly Random _random = new();

    public async Task InitializeSentences(int? n)
    {
        var count = n ?? 30;
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Value must be greater than 0.");
        }

        const string url = "https://dummyjson.com/quotes/random";

        for (var i = 0; i < count; i++)
        {
            var response = await client.GetStringAsync(url);
            var node = JsonNode.Parse(response) ?? throw new InvalidOperationException("Empty JSON response.");
            var quote = node["quote"]?.GetValue<string>() ?? throw new InvalidOperationException("Missing quote field.");
            quote = quote[0] + quote.Substring(1).ToLower();
            _sentences.Add(quote);
        }
    }

    public void TestSentences()
    {
        for (var i = 0; i < _sentences.Count; i++)
        {
            _sentences[i] = "test";
        }
    }
    
    public string GetRandomSentence()
    {
        if (_sentences.Count == 0)
        {
            throw new InvalidOperationException("No sentences available.");
        }

        return _sentences[_random.Next(_sentences.Count)];
    }
}
