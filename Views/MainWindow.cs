using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using ExamlyPro.Data;
using ExamlyPro.Models;
using ExamlyPro.Services;

namespace ExamlyPro.Views;

public sealed class MainWindow : Window
{
    private readonly UserService _users;
    private readonly ExamService _exams;
    private User? _current;
    private readonly StackPanel _content = new() { Spacing = 14 };
    private readonly Border _root = new();
    private TextBlock _toast = new();
    private DispatcherTimer? _timer;

    private static SolidColorBrush Brush(string hex) => new(Color.Parse(hex));
    private readonly IBrush _bg = Brush("#0B1020");
    private readonly IBrush _surface = Brush("#121B2E");
    private readonly IBrush _surface2 = Brush("#1A2740");
    private readonly IBrush _line = Brush("#263653");
    private readonly IBrush _text = Brush("#F4F6FC");
    private readonly IBrush _muted = Brush("#91A0BA");
    private readonly IBrush _accent = Brush("#7667F5");
    private readonly IBrush _teal = Brush("#35C7A2");
    private readonly IBrush _red = Brush("#F07886");

    public MainWindow(UserService users, ExamService exams)
    {
        _users=users; _exams=exams;
        Title="EXAMLY PRO | Examination Management";
        Width=1320; Height=850; MinWidth=1050; MinHeight=700;
        WindowStartupLocation=WindowStartupLocation.CenterScreen;
        Background=_bg;
        _exams.ExamStarted += (_,e)=>Notify(e.Message);
        _exams.ExamSubmitted += (_,e)=>Notify(e.Message);
        _exams.ExamCreated += (_,e)=>Notify(e.Message);
        _exams.QuestionAdded += (_,e)=>Notify(e.Message);
        Content=_root;
        ShowLogin();
    }

    private TextBlock Txt(string text, double size=14, bool bold=false, IBrush? color=null) =>
        new() { Text=text, FontSize=size, FontWeight=bold?FontWeight.SemiBold:FontWeight.Normal, Foreground=color??_text, TextWrapping=TextWrapping.Wrap };
    private StackPanel Stack(double spacing=10) => new() { Spacing=spacing };
    private TextBox Field(string hint, string value="", bool password=false) =>
        new() { Watermark=hint, Text=value, PasswordChar=password?'●':'\0', Padding=new Thickness(13,11), MinHeight=44, Background=Brush("#0D1628"), Foreground=_text, BorderBrush=_line, BorderThickness=new Thickness(1), CornerRadius=new CornerRadius(9), FontSize=14 };
    private Button Btn(string label, Action action, bool primary=false, bool danger=false)
    {
        var b=new Button { Content=label, Padding=new Thickness(16,11), MinHeight=42, Background=primary?_accent:(danger?Brush("#482535"):_surface2), Foreground=_text, BorderThickness=new Thickness(0), CornerRadius=new CornerRadius(9), FontSize=13, FontWeight=FontWeight.SemiBold, HorizontalContentAlignment=HorizontalAlignment.Center };
        b.Click+=(_,_)=>action(); return b;
    }
    private Border Card(Control child, int padding=18) =>
        new() { Child=child, Padding=new Thickness(padding), Background=_surface, BorderBrush=_line, BorderThickness=new Thickness(1), CornerRadius=new CornerRadius(15) };
    private void Notify(string message) { if (_toast is not null) _toast.Text=message; }

    private void ShowLogin()
    {
        var grid=new Grid { ColumnDefinitions=new ColumnDefinitions("1.1*,0.9*"), Margin=new Thickness(44) };
        var hero=new StackPanel { Spacing=20, VerticalAlignment=VerticalAlignment.Center, Margin=new Thickness(38,20,70,20) };
        var logo=new StackPanel { Orientation=Orientation.Horizontal, Spacing=10, VerticalAlignment=VerticalAlignment.Center };
        logo.Children.Add(new Border { Width=42, Height=42, CornerRadius=new CornerRadius(13), Background=_accent, Child=Txt("E",24,true), VerticalAlignment=VerticalAlignment.Center, HorizontalAlignment=HorizontalAlignment.Center });
        logo.Children.Add(Txt("EXAMLY",25,true));
        hero.Children.Add(logo);
        hero.Children.Add(Txt("Examinations,\nwithout the chaos.",42,true));
        hero.Children.Add(Txt("A modern workspace for creating assessments, conducting timed exams and understanding student performance.",17,false,_muted));
        var features=new StackPanel { Spacing=14, Margin=new Thickness(0,18,0,0) };
        foreach(var item in new[]{"01   Create and organise examinations","02   Conduct timed multiple-choice tests","03   Evaluate submissions automatically","04   Review results and student progress"})
            features.Children.Add(Txt(item,14,true,Brush("#C4CEE0")));
        hero.Children.Add(features);
        grid.Children.Add(hero);

        var form=Stack(13); form.VerticalAlignment=VerticalAlignment.Center;
        form.Children.Add(Txt("Welcome back",30,true));
        form.Children.Add(Txt("Sign in to access your examination workspace.",14,false,_muted));
        form.Children.Add(new Border { Height=8 });
        form.Children.Add(Txt("USERNAME",11,true,_muted));
        var username=Field("Enter username","admin");
        form.Children.Add(username);
        form.Children.Add(Txt("PASSWORD",11,true,_muted));
        var password=Field("Enter password","admin123",true);
        form.Children.Add(password);
        var error=Txt("",12,false,_red); form.Children.Add(error);
        form.Children.Add(Btn("Sign in  →",()=>{
            var user=_users.Login(username.Text??"",password.Text??"");
            if(user is null){error.Text="Incorrect username or password.";return;}
            _current=user; ShowShell();
        },true));
        form.Children.Add(new Border { Height=8 });
        form.Children.Add(Txt("DEMO ACCOUNTS",10,true,_muted));
        form.Children.Add(Card(new StackPanel { Spacing=7, Children={
            Txt("ADMIN     admin  /  admin123",12,true),
            Txt("STUDENT  student  /  student123",12,true)
        }},13));
        var formCard=Card(form,30);
        formCard.VerticalAlignment=VerticalAlignment.Center;
        formCard.MaxWidth=470;
        Grid.SetColumn(formCard,1); grid.Children.Add(formCard);
        _root.Child=grid;
    }

    private void ShowShell()
    {
        var layout=new Grid { ColumnDefinitions=new ColumnDefinitions("248,*") };
        var sidebar=Stack(9); sidebar.Margin=new Thickness(20,24);
        var brand=new StackPanel { Orientation=Orientation.Horizontal, Spacing=10, Margin=new Thickness(0,0,0,22) };
        brand.Children.Add(new Border { Width=38,Height=38,CornerRadius=new CornerRadius(12),Background=_accent,Child=Txt("E",22,true),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center });
        brand.Children.Add(new StackPanel { Spacing=0, Children={Txt("EXAMLY",21,true),Txt("EXAM MANAGEMENT",9,true,_muted)} });
        sidebar.Children.Add(brand);
        sidebar.Children.Add(Txt("WORKSPACE",10,true,_muted));
        sidebar.Children.Add(Nav("▦   Overview",Dashboard));
        if(_current is Admin)
        {
            sidebar.Children.Add(Nav("▤   Exams & questions",ExamsPage));
            sidebar.Children.Add(Nav("♙   Students",StudentsPage));
            sidebar.Children.Add(Nav("◷   All results",AllResultsPage));
        }
        else
        {
            sidebar.Children.Add(Nav("▤   Available exams",StudentExamsPage));
            sidebar.Children.Add(Nav("◷   My results",MyResultsPage));
        }
        sidebar.Children.Add(new Border { Height=1,Background=_line,Margin=new Thickness(0,16) });
        sidebar.Children.Add(new Border { Height=1,Background=Brush("#0E1729"),VerticalAlignment=VerticalAlignment.Stretch });
        sidebar.Children.Add(new Border { Height=10 });
        sidebar.Children.Add(Txt(_current!.FullName,14,true));
        sidebar.Children.Add(Txt(_current.GetRole(),12,false,_muted));
        sidebar.Children.Add(Btn("Sign out",()=>{_timer?.Stop();_current=null;ShowLogin();}));
        var sideBorder=new Border { Background=Brush("#0E1729"),Child=sidebar };
        layout.Children.Add(sideBorder);

        var main=new Grid { RowDefinitions=new RowDefinitions("70,*") };
        var top=new Grid { ColumnDefinitions=new ColumnDefinitions("*,Auto"),Margin=new Thickness(28,15) };
        top.Children.Add(new StackPanel { Spacing=2,Children={Txt("EXAMINATION WORKSPACE",10,true,_muted),Txt(_current.GetRole()+" portal",15,true)} });
        var profile=new Border { Background=_surface2,CornerRadius=new CornerRadius(20),Padding=new Thickness(13,8),Child=Txt(_current.FullName,12,true),VerticalAlignment=VerticalAlignment.Center };
        Grid.SetColumn(profile,1);top.Children.Add(profile);main.Children.Add(top);
        var scroll=new ScrollViewer { Content=_content,Margin=new Thickness(28,8,28,26),VerticalScrollBarVisibility=ScrollBarVisibility.Auto };
        Grid.SetRow(scroll,1);main.Children.Add(scroll);
        Grid.SetColumn(main,1);layout.Children.Add(main);
        _root.Child=layout;
        Dashboard();
    }
    private Button Nav(string title,Action action)
    {
        var b=Btn(title,action);b.HorizontalContentAlignment=HorizontalAlignment.Left;b.Padding=new Thickness(14,12);b.Background=Brush("#17243A");return b;
    }
    private void PageHeader(string title,string subtitle)
    {
        _content.Children.Clear();
        _content.Children.Add(Txt(title,29,true));
        _content.Children.Add(Txt(subtitle,14,false,_muted));
        _toast=Txt("",12,false,_teal);_content.Children.Add(_toast);
    }
    private Border Stat(string label,string value,string note,string symbol)
    {
        var stack=Stack(8);
        var top=new Grid { ColumnDefinitions=new ColumnDefinitions("*,Auto") };
        top.Children.Add(Txt(label.ToUpperInvariant(),10,true,_muted));
        var icon=new Border { Width=34,Height=34,CornerRadius=new CornerRadius(10),Background=_surface2,Child=new TextBlock { Text=symbol, FontSize=16, FontWeight=FontWeight.SemiBold, Foreground=_accent, HorizontalAlignment=HorizontalAlignment.Center, VerticalAlignment=VerticalAlignment.Center },HorizontalAlignment=HorizontalAlignment.Right };
        Grid.SetColumn(icon,1);top.Children.Add(icon);stack.Children.Add(top);
        stack.Children.Add(Txt(value,31,true));
        stack.Children.Add(Txt(note,12,false,_muted));
        return Card(stack,17);
    }
    private void Dashboard()
    {
        PageHeader("Good day, "+_current!.FullName.Split(' ')[0],"Here is what's happening in your examination workspace.");
        var exams=_exams.Exams();var results=_current is Student s?_exams.ResultsFor(s.Username):_exams.Results();
        var stats=new Grid { ColumnDefinitions=new ColumnDefinitions("*,*,*"),ColumnSpacing=14 };
        stats.Children.Add(Stat("Total examinations",exams.Count.ToString(),"Assessments in the system","▤"));
        stats.Children.Add(Stat(_current is Admin?"Registered students":"Completed exams",_current is Admin?_users.Students().Count.ToString():results.Count.ToString(),"Current records","♙"));
        var third=_current is Admin?results.Count.ToString():(results.Count==0?"—":results.Average(r=>r.Percentage).ToString("F0")+"%");
        stats.Children.Add(Stat(_current is Admin?"Submissions":"Average score",third,"Performance snapshot","◷"));
        Grid.SetColumn(stats.Children[1],1);Grid.SetColumn(stats.Children[2],2);_content.Children.Add(stats);
        _content.Children.Add(Txt(_current is Admin?"Recent examinations":"Available examinations",19,true));
        var visible= _current is Admin?exams:exams.Where(e=>e.IsPublished && e.Questions.Count>0).ToList();
        foreach(var exam in visible.Take(5))_content.Children.Add(ExamRow(exam,_current is Admin?()=>ExamDetailPage(exam):()=>TakeExam(exam)));
        if(visible.Count==0)_content.Children.Add(Empty("No examinations are available yet."));
        if(_current is Admin)
        {
            _content.Children.Add(Txt("Quick actions",18,true));
            var actions=new StackPanel { Orientation=Orientation.Horizontal,Spacing=10 };
            actions.Children.Add(Btn("＋  Create examination",ExamsPage,true));
            actions.Children.Add(Btn("♙  Manage students",StudentsPage));
            _content.Children.Add(actions);
        }
    }
    private Border ExamRow(Exam exam,Action action)
    {
        var grid=new Grid { ColumnDefinitions=new ColumnDefinitions("*,Auto") };
        var info=Stack(5);info.Children.Add(Txt(exam.Title,15,true));info.Children.Add(Txt($"{exam.Subject}   •   {exam.Questions.Count} questions   •   {exam.DurationMinutes} min   •   {exam.CalculateTotalMarks()} marks",12,false,_muted));grid.Children.Add(info);
        var button=Btn(_current is Admin?"Manage exam":"Start exam",action,true);button.VerticalAlignment=VerticalAlignment.Center;Grid.SetColumn(button,1);grid.Children.Add(button);
        return Card(grid,16);
    }
    private Border Empty(string message)=>Card(Txt(message,13,false,_muted),20);

    private void ExamsPage()
    {
        PageHeader("Exams & questions","Create assessments, manage question banks and control your examination content.");
        var title=Field("Examination title");var subject=Field("Subject / course");var duration=Field("Duration in minutes","30");
        var form=Stack(10);form.Children.Add(Txt("Create a new examination",17,true));
        var row=new Grid { ColumnDefinitions=new ColumnDefinitions("2*,*,120"),ColumnSpacing=10 };
        row.Children.Add(title);row.Children.Add(subject);Grid.SetColumn(subject,1);row.Children.Add(duration);Grid.SetColumn(duration,2);
        form.Children.Add(row);
        form.Children.Add(Btn("＋  Create examination",()=>{
            if(!int.TryParse(duration.Text,out var mins)){Notify("Duration must be a number.");return;}
            if(_exams.CreateExam(title.Text??"",subject.Text??"",mins,out var message)){ExamsPage();Notify(message);}else Notify(message);
        },true));
        _content.Children.Add(Card(form,18));
        _content.Children.Add(Txt("Your examinations",19,true));
        foreach(var exam in _exams.Exams())_content.Children.Add(ExamRow(exam,()=>ExamDetailPage(exam)));
        if(_exams.Exams().Count==0)_content.Children.Add(Empty("No exams created yet."));
    }
    private void ExamDetailPage(Exam exam)
    {
        PageHeader(exam.Title,$"{exam.Subject}  •  {exam.DurationMinutes} minutes  •  {exam.CalculateTotalMarks()} total marks");
        var q=Field("Write the question");var options=Enumerable.Range(1,4).Select(i=>Field("Option "+i)).ToArray();
        var correct=new ComboBox { ItemsSource=new[]{"Option A","Option B","Option C","Option D"},SelectedIndex=0,MinHeight=42,Background=_surface2,Foreground=_text };
        var marks=Field("Marks","1");
        var form=Stack(9);form.Children.Add(Txt("Add a multiple-choice question",17,true));form.Children.Add(q);
        var optionGrid=new Grid { ColumnDefinitions=new ColumnDefinitions("*,*"),RowDefinitions=new RowDefinitions("Auto,Auto"),ColumnSpacing=10,RowSpacing=8 };
        for(int i=0;i<4;i++){Grid.SetColumn(options[i],i%2);Grid.SetRow(options[i],i/2);optionGrid.Children.Add(options[i]);}
        form.Children.Add(optionGrid);
        var meta=new Grid { ColumnDefinitions=new ColumnDefinitions("*,140"),ColumnSpacing=10 };meta.Children.Add(correct);meta.Children.Add(marks);Grid.SetColumn(marks,1);form.Children.Add(meta);
        form.Children.Add(Btn("Save question",()=>{
            if(!int.TryParse(marks.Text,out var mark)){Notify("Marks must be a number.");return;}
            if(_exams.AddQuestion(exam,q.Text??"",options.Select(x=>x.Text??"").ToArray(),correct.SelectedIndex,mark,out var message)){ExamDetailPage(exam);Notify(message);}else Notify(message);
        },true));
        _content.Children.Add(Card(form,18));
        _content.Children.Add(Txt($"Question bank  ({exam.Questions.Count})",19,true));
        foreach(var question in exam.Questions)
        {
            var item=Stack(6);item.Children.Add(Txt($"Q{question.Id}. {question.Text}",14,true));
            item.Children.Add(Txt($"{string.Join("     •     ",question.Options)}",12,false,_muted));
            var bottom=new Grid { ColumnDefinitions=new ColumnDefinitions("*,Auto") };bottom.Children.Add(Txt($"{question.Marks} marks",11,true,_accent));
            var del=Btn("Delete",()=>{_exams.DeleteQuestion(exam,question);ExamDetailPage(exam);},false,true);Grid.SetColumn(del,1);bottom.Children.Add(del);item.Children.Add(bottom);
            _content.Children.Add(Card(item,14));
        }
        _content.Children.Add(Btn("← Back to examinations",ExamsPage));
    }
    private void StudentsPage()
    {
        PageHeader("Student directory","Create student accounts and review registered learners.");
        var name=Field("Student full name");var username=Field("Login username");var password=Field("Temporary password");
        var form=Stack(9);form.Children.Add(Txt("Register a student",17,true));
        var row=new Grid { ColumnDefinitions=new ColumnDefinitions("*,*,*"),ColumnSpacing=10 };
        row.Children.Add(name);row.Children.Add(username);Grid.SetColumn(username,1);row.Children.Add(password);Grid.SetColumn(password,2);form.Children.Add(row);
        form.Children.Add(Btn("＋  Add student",()=>{
            if(_users.AddStudent(name.Text??"",username.Text??"",password.Text??"",out var msg)){StudentsPage();Notify(msg);}else Notify(msg);
        },true));
        _content.Children.Add(Card(form,18));
        _content.Children.Add(Txt("Registered students",19,true));
        foreach(var student in _users.Students())
        {
            var grid=new Grid { ColumnDefinitions=new ColumnDefinitions("*,Auto") };
            grid.Children.Add(new StackPanel { Spacing=4,Children={Txt(student.FullName,14,true),Txt($"{student.StudentId}   •   {student.Username}",12,false,_muted)} });
            var badge=new Border { Background=Brush("#173B39"),CornerRadius=new CornerRadius(14),Padding=new Thickness(10,6),Child=Txt("ACTIVE",10,true,_teal),VerticalAlignment=VerticalAlignment.Center };Grid.SetColumn(badge,1);grid.Children.Add(badge);
            _content.Children.Add(Card(grid,14));
        }
    }
    private void AllResultsPage(){PageHeader("Examination results","Review every submitted assessment and its calculated score.");ShowResults(_exams.Results());}
    private void MyResultsPage(){PageHeader("My results","Your personal examination history and performance.");ShowResults(_exams.ResultsFor(_current!.Username));}
    private void ShowResults(IReadOnlyList<ExamResult> results)
    {
        if(results.Count==0){_content.Children.Add(Empty("No submissions recorded yet. Complete an examination to see results here."));return;}
        foreach(var result in results)
        {
            var grid=new Grid { ColumnDefinitions=new ColumnDefinitions("*,Auto") };
            grid.Children.Add(new StackPanel { Spacing=5,Children={Txt(result.ExamTitle,15,true),Txt($"{result.StudentName}   •   {result.SubmittedAt:g}",12,false,_muted)} });
            var score=new StackPanel { Spacing=4,HorizontalAlignment=HorizontalAlignment.Right,Children={Txt($"{result.Score} / {result.TotalMarks}",17,true),Txt($"{result.Percentage:F1}%   •   {result.Status}",11,true,result.Status=="PASS"?_teal:_red)} };
            Grid.SetColumn(score,1);grid.Children.Add(score);_content.Children.Add(Card(grid,15));
        }
    }
    private void StudentExamsPage()
    {
        PageHeader("Available examinations","Select an assessment to view its details and begin when ready.");
        var available=_exams.Exams().Where(e=>e.IsPublished && e.Questions.Count>0).ToList();
        foreach(var exam in available)_content.Children.Add(ExamRow(exam,()=>TakeExam(exam)));
        if(available.Count==0)_content.Children.Add(Empty("There are no published examinations available."));
    }
    private void TakeExam(Exam exam)
    {
        if(_current is not Student student || exam.Questions.Count==0)return;
        _exams.StartExam(exam,student);
        PageHeader(exam.Title,$"Timed examination  •  {exam.Questions.Count} questions  •  {exam.CalculateTotalMarks()} marks");
        var remaining=TimeSpan.FromMinutes(exam.DurationMinutes);
        var timerText=Txt("",17,true,Brush("#F4C56B"));
        _content.Children.Add(Card(new StackPanel { Spacing=5,Children={Txt("TIME REMAINING",10,true,_muted),timerText} },13));
        var selectors=new Dictionary<int,ComboBox>();
        foreach(var question in exam.Questions)
        {
            var stack=Stack(8);stack.Children.Add(Txt($"QUESTION {question.Id}     •     {question.Marks} MARKS",10,true,_accent));stack.Children.Add(Txt(question.Text,16,true));
            var combo=new ComboBox { ItemsSource=question.Options.Select((o,i)=>$"{(char)('A'+i)}.  {o}").ToList(),SelectedIndex=-1,PlaceholderText="Select your answer",MinHeight=42,Background=_surface2,Foreground=_text };
            selectors[question.Id]=combo;stack.Children.Add(combo);_content.Children.Add(Card(stack,17));
        }
        var submitted=false;
        void Finish()
        {
            if(submitted)return;submitted=true;_timer?.Stop();
            var answers=selectors.Where(x=>x.Value.SelectedIndex>=0).ToDictionary(x=>x.Key,x=>x.Value.SelectedIndex);
            var result=_exams.SubmitExam(exam,student,answers);
            PageHeader("Assessment submitted","Your answers have been evaluated and the result has been saved.");
            var resultCard=Stack(10);resultCard.Children.Add(Txt($"{result.Score} / {result.TotalMarks}",40,true));
            resultCard.Children.Add(Txt($"{result.Percentage:F1}%   •   {result.Status}",18,true,result.Status=="PASS"?_teal:_red));
            resultCard.Children.Add(Txt($"Submitted at {result.SubmittedAt:g}",12,false,_muted));
            _content.Children.Add(Card(resultCard,25));_content.Children.Add(Btn("View my results",MyResultsPage,true));
        }
        _content.Children.Add(Btn("Submit examination",Finish,true));
        _timer?.Stop();_timer=new DispatcherTimer { Interval=TimeSpan.FromSeconds(1) };
        void UpdateClock(){timerText.Text=$"{remaining:mm\\:ss}";if(remaining<=TimeSpan.Zero){Finish();return;}remaining=remaining.Subtract(TimeSpan.FromSeconds(1));}
        UpdateClock();_timer.Tick+=(_,_)=>UpdateClock();_timer.Start();
    }
}