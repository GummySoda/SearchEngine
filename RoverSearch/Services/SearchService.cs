
using System.Diagnostics;
using System.Text.RegularExpressions;
using RoverSearch.Models;

namespace RoverSearch.Services;

public class SearchService
{
    private string path = @".\Data\";

    public SearchService()
    {
    }

    public SearchResults Search(string query)
    {
        var sw = new Stopwatch();
        sw.Start();

        var results = new List<Result>();

        var searchTerms = query
            .ToLowerInvariant()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (searchTerms.Length == 0)
        {
            sw.Stop();

            return new SearchResults
            {
                Query = query,
                Results = results,
                Duration = sw.Elapsed
            };
        }

        foreach (string file in Directory.GetFiles(path))
        {
            string script = File.ReadAllText(file);
            string lowerScript = script.ToLowerInvariant();

            bool matches = searchTerms.All(term =>
                lowerScript.Contains(term));

            if (matches)
            {
                int score = searchTerms.Sum(term =>
                    Regex.Matches(lowerScript, Regex.Escape(term)).Count);

                string filename = Path.GetFileName(file);

                string season = GetHeaderValue(script, "season");
                string episode = GetHeaderValue(script, "episode");
                string title = GetHeaderValue(script, "title");
                string snippet = GetSnippet(script, searchTerms);

                results.Add(new Result
                {
                    Filename = filename,
                    Score = score,
                    Season = season,
                    Episode = episode,
                    Title = title,
                    Snippet = snippet
                });
            }
        }

        results = results
            .OrderByDescending(result => result.Score)
            .ToList();

        sw.Stop();

        return new SearchResults
        {
            Query = query,
            Results = results,
            Duration = sw.Elapsed
        };
    }

    private static string GetHeaderValue(string script, string key)
    {
        var match = Regex.Match(
            script,
            @"^\s*" + Regex.Escape(key) + @":\s*(.+?)\s*$",
            RegexOptions.IgnoreCase | RegexOptions.Multiline
        );

        return match.Success
            ? match.Groups[1].Value.Trim()
            : string.Empty;
    }


    private static string GetSnippet(string script, string[] searchTerms)
    {
        var lines = script.Split(
            new[] { "\r\n", "\n" },
            StringSplitOptions.RemoveEmptyEntries
        );

        var dialogueLines = lines.Skip(3).ToList();

        int matchIndex = dialogueLines.FindIndex(line =>
            searchTerms.Any(term =>
                line.Contains(term, StringComparison.OrdinalIgnoreCase))
        );

        if (matchIndex == -1)
        {
            return string.Empty;
        }

        int startIndex = Math.Max(0, matchIndex - 1);
        int endIndex = Math.Min(dialogueLines.Count - 1, matchIndex + 1);

        return string.Join(" ", dialogueLines
            .Skip(startIndex)
            .Take(endIndex - startIndex + 1));
    }

}
