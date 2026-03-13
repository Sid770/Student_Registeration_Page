namespace StudentRegister.Api.Dtos;

public class RegisterStudentRequest
{
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public required string DateOfBirth { get; set; }
    public required string Course { get; set; }
    public required string Address { get; set; }
}
