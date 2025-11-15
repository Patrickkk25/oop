using System;

public class WordProcessor
{
    private string sentence;

    // Constructor
    public WordProcessor(string initialSentence)
    {
        this.sentence = initialSentence ?? "";
    }

    // Counts words using basic string split.
    public int CountWords()
    {
        if (string.IsNullOrWhiteSpace(this.sentence))
        {
            return 0;
        }
        // Split by space and count how many non-empty parts there are.
        return this.sentence.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    // Replaces the first occurrence of the word and makes the result uppercase.
    public string ReplaceAndUppercase(string wordToReplace, string replacement)
    {
        // Simple string replacement only replaces the first instance found.
        string modifiedSentence = this.sentence.Replace(wordToReplace, replacement);

        return modifiedSentence.ToUpper();
    }
}

public static class Activity1
{
    public static void Main()
    {
        Console.WriteLine("--- 1. Word Manipulation Demo ---");
        string sentence = "The old dog is a good dog.";
        var processor = new WordProcessor(sentence);

        Console.WriteLine($"Original: {sentence}");
        Console.WriteLine($"Word Count: {processor.CountWords()}");

        // Note: Simple Replace() only replaces the first match.
        string replaced = processor.ReplaceAndUppercase("old", "new");
        Console.WriteLine($"Result: {replaced}");
    }
}
