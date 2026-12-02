using System.Text.Json;
using ExamlyPro.Models;
namespace ExamlyPro.Data;
public sealed class JsonStore
{
    private readonly string _folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ExamlyPro");
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };
    public JsonStore() => Directory.CreateDirectory(_folder);
    public List<T> Load<T>(string file)
    {
        var path = Path.Combine(_folder, file + ".json");
        if (!File.Exists(path)) return new();
        try { return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), _options) ?? new(); }
        catch { return new(); }
    }
    public void Save<T>(string file, IEnumerable<T> data) =>
        File.WriteAllText(Path.Combine(_folder, file + ".json"), JsonSerializer.Serialize(data, _options));
}
public sealed class UserRecord
{
    public string Username { get; set; } = "";
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Student";
    public string StudentId { get; set; } = "";
}