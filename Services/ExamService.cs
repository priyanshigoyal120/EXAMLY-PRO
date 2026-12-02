using ExamlyPro.Data;
using ExamlyPro.Models;
namespace ExamlyPro.Services;

// Custom delegate and event args are used for application activity notifications.
public delegate void ExamActivityHandler(object? sender, ExamActivityEventArgs e);
public sealed class ExamActivityEventArgs : EventArgs
{
    public string Message { get; }
    public ExamActivityEventArgs(string message) => Message = message;
}
public sealed class ExamService
{
    private readonly JsonStore _store;
    private readonly GenericRepository<Exam> _exams;
    private readonly GenericRepository<ExamResult> _results;
    public event ExamActivityHandler? ExamStarted;
    public event ExamActivityHandler? ExamSubmitted;
    public event EventHandler<ExamActivityEventArgs>? ExamCreated;
    public event EventHandler<ExamActivityEventArgs>? QuestionAdded;

    public ExamService(JsonStore store)
    {
        _store=store; _exams=new(store.Load<Exam>("exams")); _results=new(store.Load<ExamResult>("results"));
        if (_exams.GetAll().Count == 0) Seed();
    }
    private void Seed()
    {
        var exam = new Exam { Id=1, Title="C# & OOP Fundamentals", Subject="Computer Science", DurationMinutes=15 };
        exam.AddQuestion(new Question { Text="Which OOP principle bundles data and methods together?", Options=new(){"Inheritance","Encapsulation","Compilation","Iteration"}, CorrectOptionIndex=1, Marks=2 });
        exam.AddQuestion(new Question { Text="Which C# feature represents a type-safe method reference?", Options=new(){"Delegate","Namespace","Constructor","Indexer"}, CorrectOptionIndex=0, Marks=2 });
        exam.AddQuestion(new Question { Text="Which of these is a generic collection?", Options=new(){"ArrayList","List<T>","StringBuilder","Console"}, CorrectOptionIndex=1, Marks=2 });
        exam.AddQuestion(new Question { Text="Which keyword is used to derive a class?", Options=new(){"base","this","using",":"}, CorrectOptionIndex=3, Marks=2 });
        _exams.Add(exam); SaveExams();
    }
    public IReadOnlyList<Exam> Exams() => _exams.GetAll();
    public IReadOnlyList<ExamResult> Results() => _results.GetAll().OrderByDescending(x=>x.SubmittedAt).ToList();
    public IReadOnlyList<ExamResult> ResultsFor(string username) => Results().Where(x=>x.StudentUsername==username).ToList();
    public bool CreateExam(string title, string subject, int duration, out string message)
    {
        if (string.IsNullOrWhiteSpace(title) || duration < 1) { message="Enter an exam title and a valid duration."; return false; }
        var exam = new Exam { Id=_exams.GetAll().Count==0?1:_exams.GetAll().Max(x=>x.Id)+1, Title=title.Trim(), Subject=string.IsNullOrWhiteSpace(subject)?"General":subject.Trim(), DurationMinutes=duration };
        _exams.Add(exam); SaveExams(); ExamCreated?.Invoke(this,new($"Created exam: {exam.Title}")); message="Exam created successfully."; return true;
    }
    public bool AddQuestion(Exam exam, string text, string[] options, int correct, int marks, out string message)
    {
        if (string.IsNullOrWhiteSpace(text) || options.Length != 4 || options.Any(string.IsNullOrWhiteSpace) || correct < 0 || correct > 3 || marks < 1)
        { message="Complete the question, all four options, correct answer and marks."; return false; }
        exam.AddQuestion(new Question { Text=text.Trim(), Options=options.Select(x=>x.Trim()).ToList(), CorrectOptionIndex=correct, Marks=marks });
        SaveExams(); QuestionAdded?.Invoke(this,new("Question added to "+exam.Title)); message="Question added."; return true;
    }
    public bool DeleteQuestion(Exam exam, Question question)
    {
        var ok=exam.Questions.Remove(question); if(ok) SaveExams(); return ok;
    }
    public bool DeleteExam(Exam exam)
    {
        var ok=_exams.Remove(exam); if(ok) SaveExams(); return ok;
    }
    public void StartExam(Exam exam, Student student) => ExamStarted?.Invoke(this,new($"{student.FullName} started {exam.Title}"));
    public ExamResult SubmitExam(Exam exam, Student student, IDictionary<int,int> answers)
    {
        var score=exam.Questions.Where(q=>answers.TryGetValue(q.Id,out var selected) && selected==q.CorrectOptionIndex).Sum(q=>q.Marks);
        var result=new ExamResult { Id=_results.GetAll().Count==0?1:_results.GetAll().Max(x=>x.Id)+1, StudentUsername=student.Username, StudentName=student.FullName, ExamTitle=exam.Title, Score=score, TotalMarks=exam.CalculateTotalMarks() };
        _results.Add(result); _store.Save("results",_results.GetAll()); ExamSubmitted?.Invoke(this,new($"{student.FullName} submitted {exam.Title}")); return result;
    }
    private void SaveExams() => _store.Save("exams",_exams.GetAll());
}