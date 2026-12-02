using System.Security.Cryptography;
using ExamlyPro.Contracts;

namespace ExamlyPro.Models;

// Abstraction + encapsulation: common user state and authentication behaviour.
public abstract class User : IUser
{
    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    protected User() { }
    protected User(string username, string password, string fullName)
    {
        Username = username; FullName = fullName; PasswordHash = HashPassword(password);
    }
    public abstract string GetRole();
    public bool VerifyPassword(string password) => PasswordHash == HashPassword(password);
    public static string HashPassword(string password)
    {
        var salt = Convert.FromBase64String("RXhhbWx5UHJvRGVtb1NhbHQ=");
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120_000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(hash);
    }
}
public sealed class Admin : User
{
    public Admin() { }
    public Admin(string u, string p, string n) : base(u,p,n) { }
    public override string GetRole() => "Administrator";
}
public sealed class Student : User
{
    public string StudentId { get; set; } = "";
    public Student() { }
    public Student(string u, string p, string n, string id) : base(u,p,n) => StudentId = id;
    public override string GetRole() => "Student";
}