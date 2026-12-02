using ExamlyPro.Contracts;
namespace ExamlyPro.Models;
public sealed class Exam : IExam
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Subject { get; set; } = "General";
    public int DurationMinutes { get; set; } = 30;
    public bool IsPublished { get; set; } = true;
    public List<Question> Questions { get; set; } = new();
    public void AddQuestion(Question question) { question.Id = Questions.Count == 0 ? 1 : Questions.Max(q => q.Id)+1; Questions.Add(question); }
    public int CalculateTotalMarks() => Questions.Sum(q => q.Marks);
}