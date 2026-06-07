// Module 3 Discussion - COP2360
// Instantiates StringBuilder using properties, a constructor, and an expression-bodied method.

using System;
using System.Text;

public class WordProcessor
{
    public readonly string Author;
    public string Title { get; set; } = "Untitled";
    public int WordCount => _body.Trim().Split(' ').Length;

    private string _body;

    public WordProcessor(string author)
    {
        Author = author;
        _body = string.Empty;
    }

    public void Append(string text)
    {
        var sb = new StringBuilder(_body);
        if (sb.Length > 0) sb.Append(' ');
        sb.Append(text);
        _body = sb.ToString();
    }

    public string Render() => $"[{Title} by {Author}]\n{_body}\nWords: {WordCount}";
}

class Program
{
    static void Main()
    {
        var doc = new WordProcessor("Alex") { Title = "My Notes" };
        doc.Append("StringBuilder is efficient for repeated string operations.");
        doc.Append("Properties and constructors keep our classes clean and organized.");
        Console.WriteLine(doc.Render());
    }
}