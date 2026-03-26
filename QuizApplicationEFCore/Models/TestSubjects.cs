using QuizApplicationEFCore.Models;
namespace QuizApplicationEFCore.Models
{
    public class TestSubjects
    {
        public int Id { get; set; }

        public int TestId { get; set; }
        public Tests Test { get; set; } = null!;

        public int SubjectId { get; set; }
        public Subjects Subject { get; set; } = null!;

        public int MarksAllocated { get; set; }
    }
}
