namespace HRMS.Dtos.Employees
{
    public class SaveEmployeeDTO
    {
        public long? Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Position { get; set; }
        public DateTime? BirthDate { get; set; }
        public string Email { get; set; }
    }
}
