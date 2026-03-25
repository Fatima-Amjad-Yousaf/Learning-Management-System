using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AMS.Models;
using System.Security.Claims;
using System.Text;

namespace AMS.Controllers
{
    [Authorize(Roles = "3")] 
    public class StudentController : Controller
    {
        private readonly AttendanceDbContext _db;

        public StudentController(AttendanceDbContext db)
        {
            _db = db;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        private int GetStudentId()
        {
            var userId = int.Parse(User.FindFirstValue("UserId"));
            return _db.Students
                      .Where(s => s.UserId == userId)
                      .Select(s => s.StudentId)
                      .First();
        }

        [HttpGet]
        public async Task<IActionResult> AssignedCourses()
        {
            int studentId = GetStudentId();

            var courses = await _db.AssignStudents
                .Where(x => x.StudentId == studentId)
                .Select(x => new
                {
                    x.Course.CourseId,
                    x.Course.CourseCode,
                    x.Course.CourseName
                })
                .ToListAsync();

            return Json(courses);
        }

        [HttpGet]
        public async Task<IActionResult> RegisteredCourses()
        {
            int studentId = GetStudentId();

            var courses = await _db.Enrollments
                .Where(e => e.StudentId == studentId)
                .Select(e => new
                {
                    e.Course.CourseId,
                    e.Course.CourseCode,
                    e.Course.CourseName
                })
                .ToListAsync();

            return Json(courses);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterCourse(int courseId)
        {
            int studentId = GetStudentId();

            bool alreadyRegistered = await _db.Enrollments
                .AnyAsync(x => x.StudentId == studentId && x.CourseId == courseId);

            if (alreadyRegistered)
                return BadRequest("You are already registered in this course.");

            _db.Enrollments.Add(new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId
            });

            await _db.SaveChangesAsync();

            return Ok("Course registered successfully.");
        }

        [HttpPost]
        public async Task<IActionResult> UnregisterCourse(int courseId)
        {
            int studentId = GetStudentId();

            var enrollment = await _db.Enrollments
                .FirstOrDefaultAsync(x => x.StudentId == studentId && x.CourseId == courseId);

            if (enrollment == null)
                return BadRequest("Course not found.");

            _db.Enrollments.Remove(enrollment);
            await _db.SaveChangesAsync();

            return Ok("Course unregistered successfully.");
        }

        [HttpGet]
        public async Task<IActionResult> Timetable()
        {
            int studentId = GetStudentId();

            var timetable = await (
                from e in _db.Enrollments
                join at in _db.AssignTeachers on e.CourseId equals at.CourseId
                join t in _db.Teachers on at.TeacherId equals t.TeacherId
                where e.StudentId == studentId
                select new
                {
                    e.Course.CourseCode,
                    e.Course.CourseName,
                    TeacherName = t.FullName
                }
            ).ToListAsync();

            return Json(timetable);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 3)
                return BadRequest("Password must be at least 3 characters.");

            int userId = int.Parse(User.FindFirstValue("UserId"));

            var user = await _db.Users.FindAsync(userId);

            user.PasswordHash = newPassword; 
            user.IsFirstLogin = false;

            await _db.SaveChangesAsync();

            return Ok("Password updated successfully.");
        }

        [HttpGet]
        public async Task<IActionResult> Attendance()
        {
            int studentId = GetStudentId();

            var attendance = await _db.Attendances
                .Where(a => a.StudentId == studentId)
                .Select(a => new
                {
                    a.Course.CourseName,
                    a.Date,
                    Status = a.IsPresent ? "Present" : "Absent"
                })
                .ToListAsync();

            return Json(attendance);
        }

        [HttpGet]
        public async Task<IActionResult> AvailableCourses()
        {
            var courses = await _db.Courses
                .Select(c => new
                {
                    c.CourseId,
                    c.CourseCode,
                    c.CourseName
                })
                .ToListAsync();

            return Json(courses);
        }

        

        [HttpGet]
        public async Task<IActionResult> AssignedWithRegistrationStatus()
        {
            int studentId = GetStudentId();

            var data = await _db.AssignStudents
                .Where(x => x.StudentId == studentId)
                .Select(x => new
                {
                    x.Course.CourseId,
                    x.Course.CourseCode,
                    x.Course.CourseName,
                    IsRegistered = _db.Enrollments
                        .Any(e => e.StudentId == studentId && e.CourseId == x.CourseId)
                })
                .ToListAsync();

            return Json(data);
        }

        [HttpGet]
public async Task<IActionResult> CourseDetails(int courseId)
{
    int studentId = GetStudentId();

    var data = await (
        from ac in _db.AssignStudents
        join at in _db.AssignTeachers on ac.CourseId equals at.CourseId
        join t in _db.Teachers on at.TeacherId equals t.TeacherId
        where ac.StudentId == studentId && ac.CourseId == courseId
        select new
        {
            ac.Course.CourseId,
            ac.Course.CourseCode,
            ac.Course.CourseName,
            TeacherName = t.FullName,
            IsRegistered = _db.Enrollments
                .Any(e => e.StudentId == studentId && e.CourseId == courseId)
        }
    ).FirstOrDefaultAsync();

    return Json(data);
}

        [HttpGet]
        public async Task<IActionResult> StudentInfo()
        {
            int studentId = GetStudentId();

            var student = await _db.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new
                {
                    s.FullName,
                    s.RegistrationNo,
                    Section = "N/A", 
                    AssignedCourses = _db.AssignStudents.Count(a => a.StudentId == studentId),
                    RegisteredCourses = _db.Enrollments.Count(e => e.StudentId == studentId),
                    AttendancePercentage = _db.Attendances
                        .Where(a => a.StudentId == studentId)
                        .Select(a => a.IsPresent ? 1 : 0)
                        .DefaultIfEmpty(0)
                        .Average() * 100
                })
                .FirstOrDefaultAsync();

            return Json(student);
        }

        public IActionResult AssignedCoursesPage()
        {
            return View("AssignedCourses");
        }

        public IActionResult CourseRegistration()
        {
            return View();
        }

        public IActionResult RegisteredCoursesPage()
        {
            return View("RegisteredCourses");
        }

        public IActionResult TimetablePage()
        {
            return View("Timetable");
        }

        public IActionResult AttendancePage()
        {
            return View("Attendance");
        }

        public IActionResult MyRegisteredCourses()
        {
            return View();
        }




    }
}
