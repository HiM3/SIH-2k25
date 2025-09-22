using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIH.Domain.Entities;

namespace SIH.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("user");
            builder.HasKey(x => x.UserId);
            builder.Property(x => x.UserId).HasColumnName("user_id");
            builder.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(200);
            builder.Property(x => x.Email).HasColumnName("email").HasMaxLength(200);
            builder.Property(x => x.Dob).HasColumnName("dob");
            builder.Property(x => x.PasswordHash).HasColumnName("password_hash");
            builder.Property(x => x.IsActive).HasColumnName("is_active");
            builder.Property(x => x.CreatedAt).HasColumnName("created_at");
            builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        }
    }

    public class ContactDetailConfiguration : IEntityTypeConfiguration<ContactDetail>
    {
        public void Configure(EntityTypeBuilder<ContactDetail> builder)
        {
            builder.ToTable("contact_details");
            builder.HasKey(x => x.ContactDetailId);
            builder.Property(x => x.ContactDetailId).HasColumnName("contact_id");
            builder.Property(x => x.UserId).HasColumnName("user_id");
            builder.Property(x => x.ContactType).HasColumnName("contact_type");
            builder.Property(x => x.ContactValue).HasColumnName("contact_value");
            builder.Property(x => x.IsPrimary).HasColumnName("is_primary");
            builder.HasOne(x => x.User).WithMany(u => u.ContactDetails).HasForeignKey(x => x.UserId);
        }
    }

    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("role");
            builder.HasKey(x => x.RoleId);
            builder.Property(x => x.RoleId).HasColumnName("role_id");
            builder.Property(x => x.RoleName).HasColumnName("role_name");
        }
    }

    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable("user_role");
            builder.HasKey(x => x.UserRoleId);
            builder.Property(x => x.UserRoleId).HasColumnName("user_role_id");
            builder.Property(x => x.UserId).HasColumnName("user_id");
            builder.Property(x => x.RoleId).HasColumnName("role_id");
        }
    }

    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("department");
            builder.HasKey(x => x.DepartmentId);
            builder.Property(x => x.DepartmentId).HasColumnName("dept_id");
            builder.Property(x => x.DepartmentName).HasColumnName("dept_name");
        }
    }

    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("course");
            builder.HasKey(x => x.CourseId);
            builder.Property(x => x.CourseId).HasColumnName("course_id");
            builder.Property(x => x.DepartmentId).HasColumnName("dept_id");
            builder.Property(x => x.CourseName).HasColumnName("course_name");
            builder.Property(x => x.CourseCode).HasColumnName("course_code");
        }
    }

    public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> builder)
        {
            builder.ToTable("subject");
            builder.HasKey(x => x.SubjectCode);
            builder.Property(x => x.SubjectCode).HasColumnName("subject_code");
            builder.Property(x => x.CourseId).HasColumnName("course_id");
            builder.Property(x => x.SubjectName).HasColumnName("subject_name");
            builder.Property(x => x.Credits).HasColumnName("credits");
        }
    }

    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("student");
            builder.HasKey(x => x.StudentId);
            builder.Property(x => x.StudentId).HasColumnName("student_id");
            builder.Property(x => x.UserId).HasColumnName("user_id");
            builder.Property(x => x.DepartmentId).HasColumnName("dept_id");
            builder.Property(x => x.CourseId).HasColumnName("course_id");
            builder.Property(x => x.AdmissionDate).HasColumnName("admission_date");
            builder.Property(x => x.Verified).HasColumnName("verified");
        }
    }

    public class GuardianConfiguration : IEntityTypeConfiguration<Guardian>
    {
        public void Configure(EntityTypeBuilder<Guardian> builder)
        {
            builder.ToTable("guardian");
            builder.HasKey(x => x.GuardianId);
            builder.Property(x => x.GuardianId).HasColumnName("guardian_id");
            builder.Property(x => x.StudentId).HasColumnName("student_id");
            builder.Property(x => x.Name).HasColumnName("name");
            builder.Property(x => x.Relationship).HasColumnName("relationship");
            builder.Property(x => x.Mobile).HasColumnName("mobile");
            builder.Property(x => x.Address).HasColumnName("address");
        }
    }

    public class AdmissionConfiguration : IEntityTypeConfiguration<Admission>
    {
        public void Configure(EntityTypeBuilder<Admission> builder)
        {
            builder.ToTable("admission");
            builder.HasKey(x => x.AdmissionId);
            builder.Property(x => x.AdmissionId).HasColumnName("admission_id");
            builder.Property(x => x.FullName).HasColumnName("full_name");
            builder.Property(x => x.Email).HasColumnName("email");
            builder.Property(x => x.Dob).HasColumnName("dob");
            builder.Property(x => x.ContactNo).HasColumnName("contact_no");
            builder.Property(x => x.Address).HasColumnName("address");
            builder.Property(x => x.DepartmentId).HasColumnName("dept_id");
            builder.Property(x => x.CourseId).HasColumnName("course_id");
            builder.Property(x => x.AppliedOn).HasColumnName("applied_on");
            builder.Property(x => x.Verified).HasColumnName("verified");
            builder.Property(x => x.Confirmed).HasColumnName("confirmed");
            builder.Property(x => x.CreatedAt).HasColumnName("created_at");
            builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        }
    }

    public class HostelConfiguration : IEntityTypeConfiguration<Hostel>
    {
        public void Configure(EntityTypeBuilder<Hostel> builder)
        {
            builder.ToTable("hostel");
            builder.HasKey(x => x.HostelId);
            builder.Property(x => x.HostelId).HasColumnName("hostel_id");
            builder.Property(x => x.HostelName).HasColumnName("hostel_name");
            builder.Property(x => x.Type).HasColumnName("type");
        }
    }

    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.ToTable("room");
            builder.HasKey(x => x.RoomId);
            builder.Property(x => x.RoomId).HasColumnName("room_id");
            builder.Property(x => x.HostelId).HasColumnName("hostel_id");
            builder.Property(x => x.RoomNo).HasColumnName("room_no");
            builder.Property(x => x.Capacity).HasColumnName("capacity");
            builder.Property(x => x.OccupancyStatus).HasColumnName("occupancy_status");
        }
    }

    public class HostelAllocationConfiguration : IEntityTypeConfiguration<HostelAllocation>
    {
        public void Configure(EntityTypeBuilder<HostelAllocation> builder)
        {
            builder.ToTable("hostel_allocation");
            builder.HasKey(x => x.HostelAllocationId);
            builder.Property(x => x.HostelAllocationId).HasColumnName("allocation_id");
            builder.Property(x => x.StudentId).HasColumnName("student_id");
            builder.Property(x => x.HostelId).HasColumnName("hostel_id");
            builder.Property(x => x.RoomId).HasColumnName("room_id");
            builder.Property(x => x.StartDate).HasColumnName("start_date");
            builder.Property(x => x.EndDate).HasColumnName("end_date");
            builder.Property(x => x.Status).HasColumnName("status");
            builder.Property(x => x.CreatedAt).HasColumnName("created_at");
            builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        }
    }

    public class FeeConfiguration : IEntityTypeConfiguration<Fee>
    {
        public void Configure(EntityTypeBuilder<Fee> builder)
        {
            builder.ToTable("fees");
            builder.HasKey(x => x.FeeId);
            builder.Property(x => x.FeeId).HasColumnName("fee_id");
            builder.Property(x => x.StudentId).HasColumnName("student_id");
            builder.Property(x => x.FeeType).HasColumnName("fee_type");
            builder.Property(x => x.Amount).HasColumnName("amount");
            builder.Property(x => x.PaidOn).HasColumnName("paid_on");
            builder.Property(x => x.ReceiptNo).HasColumnName("receipt_no");
            builder.Property(x => x.PaymentStatus).HasColumnName("payment_status");
            builder.Property(x => x.PaymentMode).HasColumnName("payment_mode");
            builder.Property(x => x.CreatedAt).HasColumnName("created_at");
            builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        }
    }

    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("library");
            builder.HasKey(x => x.BookId);
            builder.Property(x => x.BookId).HasColumnName("book_id");
            builder.Property(x => x.Title).HasColumnName("title");
            builder.Property(x => x.Author).HasColumnName("author");
            builder.Property(x => x.Isbn).HasColumnName("isbn");
            builder.Property(x => x.Copies).HasColumnName("copies");
        }
    }

    public class BookIssueConfiguration : IEntityTypeConfiguration<BookIssue>
    {
        public void Configure(EntityTypeBuilder<BookIssue> builder)
        {
            builder.ToTable("book_issue");
            builder.HasKey(x => x.BookIssueId);
            builder.Property(x => x.BookIssueId).HasColumnName("issue_id");
            builder.Property(x => x.BookId).HasColumnName("book_id");
            builder.Property(x => x.UserId).HasColumnName("user_id");
            builder.Property(x => x.IssueDate).HasColumnName("issue_date");
            builder.Property(x => x.ReturnDate).HasColumnName("return_date");
            builder.Property(x => x.Status).HasColumnName("status");
        }
    }

    public class ExamConfiguration : IEntityTypeConfiguration<Exam>
    {
        public void Configure(EntityTypeBuilder<Exam> builder)
        {
            builder.ToTable("exam");
            builder.HasKey(x => x.ExamId);
            builder.Property(x => x.ExamId).HasColumnName("exam_id");
            builder.Property(x => x.DepartmentId).HasColumnName("dept_id");
            builder.Property(x => x.SubjectCode).HasColumnName("subject_code");
            builder.Property(x => x.ExamType).HasColumnName("exam_type");
            builder.Property(x => x.AssessmentType).HasColumnName("assessment_type");
            builder.Property(x => x.MaxMarks).HasColumnName("max_marks");
            builder.Property(x => x.ExamDate).HasColumnName("exam_date");
            builder.Property(x => x.CreatedBy).HasColumnName("created_by");
            builder.Property(x => x.CreatedAt).HasColumnName("created_at");
            builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        }
    }

    public class ResultConfiguration : IEntityTypeConfiguration<Result>
    {
        public void Configure(EntityTypeBuilder<Result> builder)
        {
            builder.ToTable("result");
            builder.HasKey(x => x.ResultId);
            builder.Property(x => x.ResultId).HasColumnName("result_id");
            builder.Property(x => x.ExamId).HasColumnName("exam_id");
            builder.Property(x => x.StudentId).HasColumnName("student_id");
            builder.Property(x => x.Marks).HasColumnName("marks");
            builder.Property(x => x.Grade).HasColumnName("grade");
        }
    }
}