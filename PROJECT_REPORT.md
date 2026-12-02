# PROJECT REPORT
## EXAMLY PRO — ONLINE EXAMINATION MANAGEMENT SYSTEM

### 1. Introduction
EXAMLY PRO is a cross-platform desktop application developed using C# and .NET 10 with Avalonia UI. It supports administrator and student workflows for managing multiple-choice examinations, conducting timed assessments, automatically evaluating answers and reviewing results.

### 2. Objectives
- Provide a graphical examination management application.
- Separate administrator and student roles.
- Allow administrators to create exams and question banks.
- Allow students to complete timed assessments.
- Automatically calculate marks, percentages and pass/fail status.
- Demonstrate the required C# syllabus concepts.

### 3. Technology Stack
C#, .NET 10, Avalonia UI 11.3.9, JSON file storage, Visual Studio Code.

### 4. System Modules
**Authentication:** Validates administrator and student demo accounts.
**Admin dashboard:** Shows examination, student and submission counts.
**Exam management:** Creates exams and adds/deletes MCQ questions.
**Student management:** Registers local student accounts.
**Student examination:** Displays questions, tracks remaining time and submits answers.
**Evaluation and results:** Awards question marks for correct answers and stores the result.

### 5. OOP Concepts
**Encapsulation:** User authentication details and verification behaviour are grouped in the User model.
**Inheritance:** Admin and Student inherit from abstract User.
**Abstraction:** User is abstract and contracts are defined through interfaces.
**Polymorphism:** Admin and Student override GetRole(), allowing derived objects to be handled through the User type.

### 6. Generic Classes
GenericRepository<T> is a reusable generic repository implementing IRepository<T>. The same implementation can manage collections of different model types without duplicating collection logic.

### 7. Interfaces
IUser defines role and password-verification behaviour. IExam defines question addition and total-mark calculation. IRepository<T> defines generic collection operations.

### 8. Delegates and Events
ExamActivityHandler is a custom delegate used for activity notifications. ExamService publishes ExamStarted and ExamSubmitted events using the delegate, plus ExamCreated and QuestionAdded events. The desktop UI subscribes to these events to display activity messages.

### 9. Data Storage
Users, exams and results are persisted in JSON files under the operating system's Application Data directory. The application reloads these records on startup.

### 10. Examination Workflow
1. Student signs in.
2. Student selects an available exam.
3. The system raises the ExamStarted event.
4. Questions and answer options are displayed.
5. The countdown timer runs.
6. Student submits manually or the timer expires.
7. The system compares selected option indexes with correct option indexes.
8. Marks and percentage are calculated.
9. Result and submission time are stored.
10. The ExamSubmitted event is raised.

### 11. Testing
| Test case | Expected outcome |
|---|---|
| Admin login | Admin dashboard appears |
| Student login | Student dashboard appears |
| Create exam | Exam is saved and listed |
| Add MCQ | Question appears in question bank |
| Delete question | Question is removed |
| Register student | Student account is saved |
| Start exam | Timer starts and start event is raised |
| Submit answers | Score is calculated |
| Timer expiry | Exam auto-submits |
| View results | Correct student's results are shown |
| Restart application | Saved data is reloaded |

### 12. Limitations
The application is a local academic prototype. It does not provide networked multi-user examination sessions, proctoring, relational database support, audit logging or distributed authentication. The demonstration password hashing configuration must be replaced with unique per-user salts and production credential controls before real deployment.

### 13. Future Scope
Possible improvements include SQLite or SQL Server integration, question randomisation, negative marking, PDF result reports, audit logs, role administration, remote examination sessions and proctoring.

### 14. Conclusion
EXAMLY PRO demonstrates a modular C# desktop examination workflow and covers OOP, generic classes, interfaces, delegates and events through a practical application.
