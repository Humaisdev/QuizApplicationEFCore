namespace QuizApplicationEFCore.DTO.RequestDTO
{
    public class CreateTestRequest
    {
        public string TestName { get; set; } = string.Empty;
        public int TotalMarks { get; set; }
        public DateTime TestDate { get; set; }

        public List<CreateTestSubjectLineRequest> Subjects { get; set; } = new();
    }
}
