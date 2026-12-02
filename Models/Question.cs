namespace ExamlyPro.Models;
public sealed class Question
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public List<string> Options { get; set; } = new();
    public int CorrectOptionIndex { get; set; }
    public int Marks { get; set; } = 1;
}