using System.Text;

namespace AlgorithmWorker.ExtensibleProcessors;

public interface ITextProcessor
{
    string Process(string text);
}

// --- Processors ---

public class TrimProcessor : ITextProcessor
{
    public string Process(string text)
    {
        return text?.Trim();
    }
}

public class RemovePunctuationProcessor : ITextProcessor
{
    public string Process(string text)
    {
        if (text == null)
            return null;

        StringBuilder sb = new StringBuilder(text.Length);

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (!char.IsPunctuation(c))
                sb.Append(c);
        }

        return sb.ToString();
    }
}

public class CompressWhitespaceProcessor : ITextProcessor
{
    public string Process(string text)
    {
        if (text == null)
            return null;

        var sb = new StringBuilder(text.Length);
        bool prevWasSpace = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (c == ' ')
            {
                if (!prevWasSpace)
                {
                    sb.Append(' ');
                    prevWasSpace = true;
                }
            }
            else
            {
                sb.Append(c);
                prevWasSpace = false;
            }
        }

        return sb.ToString();
    }
}

// --- Pipeline ---

public class TextPipeline
{
    private readonly ITextProcessor[] _processors;

    public TextPipeline(ITextProcessor[] processors)
    {
        _processors = processors;
    }

    public string Run(string text)
    {
        string result = text;

        for (int i = 0; i < _processors.Length; i++)
        {
            result = _processors[i].Process(result);
        }

        return result;
    }
}

// --- Solution ---

public static class Solution
{
    public static string ProcessText(string[] processorNames, string text)
    {
        var processors = new List<ITextProcessor>();

        for (int i = 0; i < processorNames.Length; i++)
        {
            var processor = CreateProcessor(processorNames[i]);

            if (processor != null)
                processors.Add(processor);
        }

        var pipeline = new TextPipeline(processors.ToArray());
        return pipeline.Run(text);
    }

    private static ITextProcessor CreateProcessor(string name)
    {
        switch (name?.ToLower())
        {
            case "trim":
                return new TrimProcessor();

            case "removepunctuation":
                return new RemovePunctuationProcessor();

            case "compress":
                return new CompressWhitespaceProcessor();

            default:
                throw new ArgumentException($"Unknown processor: {name}");
        }
    }
}