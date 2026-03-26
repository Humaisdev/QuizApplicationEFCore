using QuizApplicationEFCore.Models;

public class Subjects
{
    public int Id { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int CreditHours { get; set; }

    public ICollection<TestSubjects> TestSubjects { get; set; } = new List<TestSubjects>();
}