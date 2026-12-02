using ExamlyPro.Models;
namespace ExamlyPro.Contracts;
public interface IExam
{
    void AddQuestion(Question question);
    int CalculateTotalMarks();
}