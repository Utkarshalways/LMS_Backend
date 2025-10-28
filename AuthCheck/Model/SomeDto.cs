using System.Globalization;

namespace AuthCheck.Model
{
    public class SomeDto
    {
    }


    public class CourseCreateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsPublished { get; set; }

        //public string username { get; set; }
        public List<ModuleCreateDto> Modules { get; set; } = new();
        public List<AssignmentCreateDto> Assignments { get; set; } = new();
        public List<TestCreateDto> Tests { get; set; } = new();
        public List<EnrollmentCreateDto> Enrollments { get; set; } = new();
    }

    public class CourseReadDto
    {
        public long CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsPublished { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<ModuleReadDto> Modules { get; set; }
        public List<AssignmentReadDto> Assignments { get; set; }
        public List<TestReadDto> Tests { get; set; }
        public List<EnrollmentReadDto> Enrollments { get; set; }
    }

    public class CourseUpdateDto
    {
        public long CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsPublished { get; set; }
    }

    // --------- MODULE DTOs -----------
    public class ModuleCreateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public long CourseId { get; set; }
        public List<ContentItemCreateDto> ContentItems { get; set; } = new();
    }

    public class ModuleReadDto
    {
        public long ModuleId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long CourseId { get; set; }
        public List<ContentItemReadDto> ContentItems { get; set; }

        public List<AssignmentReadDto> Assignments { get; set; }
    }

    public class ModuleUpdateDto
    {
        public long ModuleId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }

    // --------- CONTENT ITEM DTOs -----------
    public class ContentItemCreateDto
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public long ModuleId { get; set; }
    }

    public class ContentItemReadDto
    {
        public long ContentItemId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public long ModuleId { get; set; }
    }

    public class ContentItemUpdateDto
    {
        public long ContentItemId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
    }

    // --------- ASSIGNMENT DTOs -----------
    public class AssignmentCreateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public long ModuleId { get; set; }
    }

    public class AssignmentReadDto
    {
        public long AssignmentId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public long ModuleId { get; set; }
    }

    public class AssignmentUpdateDto
    {
        public long AssignmentId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }

    // --------- TEST DTOs -----------
    public class TestCreateDto
    {
        public string Title { get; set; }
        public long CourseId { get; set; }
    }

    public class TestReadDto
    {
        public long TestId { get; set; }
        public string Title { get; set; }
        public long CourseId { get; set; }
    }

    public class TestUpdateDto
    {
        public long TestId { get; set; }
        public string Title { get; set; }
    }

    // --------- ENROLLMENT DTOs -----------
    public class EnrollmentCreateDto
    {
        public long CourseId { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; }
    }

    public class EnrollmentReadDto
    {
        public long EnrollmentId { get; set; }
        public long CourseId { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; }
    }

    public class EnrollmentUpdateDto
    {
        public long EnrollmentId { get; set; }
        public string Status { get; set; }
    }
}


public class UserWithRolesDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public List<string> Roles { get; set; } = new();
}



public class UserProfileDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public List<string> Roles { get; set; } = new();
}