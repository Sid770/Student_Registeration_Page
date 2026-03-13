namespace StudentRegister.Api.Models;

public class StudentRegistration
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public required string DateOfBirth { get; set; }
    public required string Course { get; set; }
    public required string Address { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
