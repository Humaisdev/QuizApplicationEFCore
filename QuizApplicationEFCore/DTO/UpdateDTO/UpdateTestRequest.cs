namespace QuizApplicationEFCore.DTO.UpdateDTO
{
    public class UpdateTestRequest
    {
        public string TestName { get; set; } = string.Empty;
        public int TotalMarks { get; set; }
        public DateTime TestDate { get; set; }

        public List<UpdateTestSubjectLineRequest> Subjects { get; set; } = new();
    }
}
