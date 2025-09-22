namespace SIH.Contracts.Dtos
{
    public record UserDto(long UserId, string FullName, string Email, bool IsActive);
    public record DepartmentDto(long DepartmentId, string DepartmentName);
    public record CourseDto(long CourseId, long DepartmentId, string CourseName, string CourseCode);
    public record StudentDto(long StudentId, long UserId, long DepartmentId, long CourseId, bool Verified);
}