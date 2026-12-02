namespace ExamlyPro.Models;
public sealed class ExamResult
{
    public int Id { get; set; }
    public string StudentUsername { get; set; } = "";
    public string StudentName { get; set; } = "";
    public string ExamTitle { get; set; } = "";
    public int Score { get; set; }
    public int TotalMarks { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
    public double Percentage => TotalMarks == 0 ? 0 : Score * 100.0 / TotalMarks;
    public string Status => Percentage >= 40 ? "PASS" : "FAIL";
}