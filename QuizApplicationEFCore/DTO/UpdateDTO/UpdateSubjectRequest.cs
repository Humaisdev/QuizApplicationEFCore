namespace QuizApplicationEFCore.DTO.UpdateDTO
{
    public class UpdateSubjectRequest
    {
        public string SubjectCode { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public int CreditHours { get; set; }
    }
}
