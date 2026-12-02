# EXAMLY PRO — Online Examination Management System

A desktop application built with C#/.NET 10 and Avalonia UI 11.3.9. Designed for macOS, Windows and Linux.

## Run
Requirements: .NET 10 SDK and internet access for the first NuGet restore.

```bash
dotnet --version
dotnet restore
dotnet build
dotnet run
```

Open the folder containing `ExamlyPro.csproj` in VS Code. Run commands in that folder.

## Demo accounts
- Admin: `admin` / `admin123`
- Student: `student` / `student123`

## Included functionality
### Administrator
- Dashboard with exam, student and submission statistics
- Create examinations with subject and duration
- Add and delete multiple-choice questions
- Register student accounts
- View all examination results

### Student
- Student dashboard
- View available assessments
- Attempt timed multiple-choice exams
- Automatic submission when the timer expires
- Automatic marking, percentage and PASS/FAIL status
- View personal result history

## Syllabus concepts
- OOP: encapsulation, inheritance, abstraction and polymorphism (`User`, `Admin`, `Student`)
- Generic class: `GenericRepository<T>`
- Interfaces: `IUser`, `IExam`, `IRepository<T>`
- Delegate: `ExamActivityHandler`
- Events: `ExamStarted`, `ExamSubmitted`, `ExamCreated`, `QuestionAdded`

## Data storage
The app stores users, exams and results as JSON under the operating system's Application Data directory in `ExamlyPro`. Data remains after closing and reopening the application.

## Notes
This is a local academic prototype, not a secure production examination platform. It does not provide online multi-device sessions, proctoring, audit logging, database concurrency or secure distributed authentication. Password hashing uses PBKDF2 with a fixed demonstration salt; production systems must use a unique random salt per user and a secure credential-management design.
