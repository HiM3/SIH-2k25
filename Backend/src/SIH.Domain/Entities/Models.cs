namespace SIH.Domain.Entities
{
    public class User
    {
        public long UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly? Dob { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<ContactDetail> ContactDetails { get; set; } = new List<ContactDetail>();
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }

    public class ContactDetail
    {
        public long ContactDetailId { get; set; }
        public long UserId { get; set; }
        public string ContactType { get; set; } = string.Empty;
        public string ContactValue { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public User? User { get; set; }
    }

    public class Role
    {
        public long RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }

    public class UserRole
    {
        public long UserRoleId { get; set; }
        public long UserId { get; set; }
        public long RoleId { get; set; }
        public User? User { get; set; }
        public Role? Role { get; set; }
    }

    public class Department
    {
        public long DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }

    public class Course
    {
        public long CourseId { get; set; }
        public long DepartmentId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public Department? Department { get; set; }
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }

    public class Subject
    {
        public string SubjectCode { get; set; } = string.Empty;
        public long CourseId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public int Credits { get; set; }
        public Course? Course { get; set; }
    }

    public class Student
    {
        public long StudentId { get; set; }
        public long UserId { get; set; }
        public long DepartmentId { get; set; }
        public long CourseId { get; set; }
        public DateOnly? AdmissionDate { get; set; }
        public bool Verified { get; set; }
        public User? User { get; set; }
        public Department? Department { get; set; }
        public Course? Course { get; set; }
        public ICollection<Guardian> Guardians { get; set; } = new List<Guardian>();
    }

    public class Guardian
    {
        public long GuardianId { get; set; }
        public long StudentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Relationship { get; set; } = string.Empty;
        public string? Mobile { get; set; }
        public string? Address { get; set; }
        public Student? Student { get; set; }
    }

    public class Admission
    {
        public long AdmissionId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly? Dob { get; set; }
        public string? ContactNo { get; set; }
        public string? Address { get; set; }
        public long DepartmentId { get; set; }
        public long CourseId { get; set; }
        public DateOnly AppliedOn { get; set; }
        public bool Verified { get; set; }
        public bool Confirmed { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class Hostel
    {
        public long HostelId { get; set; }
        public string HostelName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }

    public class Room
    {
        public long RoomId { get; set; }
        public long HostelId { get; set; }
        public string RoomNo { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string OccupancyStatus { get; set; } = string.Empty;
        public Hostel? Hostel { get; set; }
    }

    public class HostelAllocation
    {
        public long HostelAllocationId { get; set; }
        public long StudentId { get; set; }
        public long HostelId { get; set; }
        public long RoomId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class Fee
    {
        public long FeeId { get; set; }
        public long StudentId { get; set; }
        public string FeeType { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateOnly? PaidOn { get; set; }
        public string? ReceiptNo { get; set; }
        public string PaymentStatus { get; set; } = "PENDING";
        public string? PaymentMode { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class Book
    {
        public long BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public string? Isbn { get; set; }
        public int Copies { get; set; }
    }

    public class BookIssue
    {
        public long BookIssueId { get; set; }
        public long BookId { get; set; }
        public long UserId { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly? ReturnDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class Exam
    {
        public long ExamId { get; set; }
        public long DepartmentId { get; set; }
        public string SubjectCode { get; set; } = string.Empty;
        public string ExamType { get; set; } = string.Empty;
        public string AssessmentType { get; set; } = string.Empty;
        public int MaxMarks { get; set; }
        public DateOnly ExamDate { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class Result
    {
        public long ResultId { get; set; }
        public long ExamId { get; set; }
        public long StudentId { get; set; }
        public int Marks { get; set; }
        public string Grade { get; set; } = string.Empty;
    }
}