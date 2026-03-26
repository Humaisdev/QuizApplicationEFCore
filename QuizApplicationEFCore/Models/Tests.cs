namespace QuizApplicationEFCore.Models
{
    public class Tests
    {
        public int Id { get; set; }
        public string TestName { get; set; } = string.Empty;
        public int TotalMarks { get; set; }
        public DateTime TestDate { get; set; }

        public ICollection<TestSubjects> TestSubjects { get; set; } = new List<TestSubjects>();
    }
}
