using ExamlyPro.Data;
using ExamlyPro.Models;
using ExamlyPro.Services;
namespace ExamlyPro.Services;
public sealed class UserService
{
    private readonly JsonStore _store;
    private readonly GenericRepository<UserRecord> _users;
    public UserService(JsonStore store)
    {
        _store = store; _users = new(store.Load<UserRecord>("users"));
        if (_users.GetAll().Count == 0)
        {
            _users.Add(new UserRecord { Username="admin", FullName="System Administrator", PasswordHash=User.HashPassword("admin123"), Role="Administrator" });
            _users.Add(new UserRecord { Username="student", FullName="Alex Morgan", PasswordHash=User.HashPassword("student123"), Role="Student", StudentId="STU-001" });
            Save();
        }
    }
    public User? Login(string username, string password)
    {
        var row = _users.GetAll().FirstOrDefault(x => x.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase));
        if (row == null || row.PasswordHash != User.HashPassword(password)) return null;
        return row.Role == "Administrator"
            ? new Admin { Username=row.Username, FullName=row.FullName, PasswordHash=row.PasswordHash }
            : new Student { Username=row.Username, FullName=row.FullName, PasswordHash=row.PasswordHash, StudentId=row.StudentId };
    }
    public IReadOnlyList<UserRecord> Students() => _users.GetAll().Where(x => x.Role == "Student").ToList();
    public bool AddStudent(string name, string username, string password, out string message)
    {
        username = username.Trim();
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(username) || password.Length < 6)
        { message = "Enter a name, username and password of at least 6 characters."; return false; }
        if (_users.GetAll().Any(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        { message = "That username already exists."; return false; }
        _users.Add(new UserRecord { Username=username, FullName=name.Trim(), PasswordHash=User.HashPassword(password), Role="Student", StudentId="STU-" + DateTime.Now.ToString("yyMMddHHmmss") });
        Save(); message = "Student account created."; return true;
    }
    private void Save() => _store.Save("users", _users.GetAll());
}