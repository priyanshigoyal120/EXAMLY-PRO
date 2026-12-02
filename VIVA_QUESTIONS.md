# Viva Questions and Answers

1. **What is EXAMLY PRO?** A C# desktop application for examination creation, timed MCQ tests and result management.
2. **Why .NET?** It provides a managed runtime, C# language support and a broad class library.
3. **Why Avalonia?** It is a cross-platform .NET UI framework for desktop applications.
4. **What is encapsulation?** Combining state and related behaviour in a class while controlling access.
5. **What is inheritance?** Deriving a class from another class to reuse and specialise behaviour.
6. **What is abstraction?** Exposing essential operations while hiding implementation details.
7. **What is polymorphism?** Using a common base type or interface while derived types provide their own implementation.
8. **Where is inheritance used?** Admin and Student derive from User.
9. **What is a generic class?** A class parameterised by a type; GenericRepository<T> can hold different model types.
10. **What is an interface?** A contract that implementing classes agree to fulfil.
11. **What is a delegate?** A type-safe reference to a method with a matching signature.
12. **What is an event?** A publisher-subscriber notification mechanism built on delegates.
13. **Which events are used?** ExamStarted, ExamSubmitted, ExamCreated and QuestionAdded.
14. **How are marks calculated?** The selected option index is compared with the correct option index; question marks are added for each correct answer.
15. **Where is data saved?** JSON files in the operating system's Application Data directory.
16. **What happens when the timer expires?** The same submission routine runs automatically and evaluates selected answers.
17. **Is it production-ready?** No. It is an academic prototype and requires stronger authentication, database and deployment architecture for real examinations.
