namespace Itmo.ObjectOrientedProgramming.Lab4.FileSystemFiles.Utils;

public static class InputLineParser
{
    public static IList<string> TryParse(string? input)
    {
        if (string.IsNullOrEmpty(input))
            return new List<string>();

        if (!ContainsQuotes(input))
            return SplitWithoutQuotes(input);

        if (HasUnmatchedQuotes(input))
            return new List<string>();

        return ParseWithQuotes(input);
    }

    private static bool ContainsQuotes(string input)
    {
        return input.Contains('\"', StringComparison.Ordinal);
    }

    private static bool HasUnmatchedQuotes(string input)
    {
        return input.Count(c => c == '\"') % 2 == 1;
    }

    private static List<string> SplitWithoutQuotes(string input)
    {
        return input.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    private static List<string> ParseWithQuotes(string input)
    {
        var tokens = new List<string>();
        int currentPosition = 0;

        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] != '\"')
                continue;

            tokens.AddRange(input[currentPosition..i]
                .Split(' ', StringSplitOptions.RemoveEmptyEntries));

            int contentStart = i + 1;
            int closingQuote = input.IndexOf('\"', contentStart);
            tokens.Add(input[contentStart..closingQuote]);

            i = closingQuote;
            currentPosition = closingQuote + 1;
        }

        if (currentPosition < input.Length)
        {
            tokens.AddRange(input[currentPosition..]
                .Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        return tokens;
    }
}