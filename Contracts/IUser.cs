namespace ExamlyPro.Contracts;
public interface IUser
{
    string GetRole();
    bool VerifyPassword(string password);
}