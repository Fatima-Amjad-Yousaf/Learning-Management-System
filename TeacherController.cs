using AMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace AMS.Controllers
{
    [Authorize(Roles = "2")] 
    public class TeacherController : Controller
    {
        private readonly AttendanceDbContext _db;

        public TeacherController(AttendanceDbContext db)
        {
            _db = db;
        }

        public IActionResult Dashboard()
        {
            int teacherId = GetTeacherId();

            var totalCourses = _db.AssignTeachers.Count(x => x.TeacherId == teacherId);
            var totalStudents = _db.AssignTeachers
                .Where(x => x.TeacherId == teacherId)
                .SelectMany(x => x.Course.AssignStudents)
                .Select(x => x.StudentId)
                .Distinct()
                .Count();

            ViewBag.TotalCourses = totalCourses;
            ViewBag.TotalStudents = totalStudents;

            return View();
        }

        public IActionResult Courses()
        {
            int teacherId = GetTeacherId();

            var courses = _db.AssignTeachers
                .Where(x => x.TeacherId == teacherId)
                .Include(x => x.Course)
                .Select(x => x.Course)
                .ToList();

            return View(courses);
        }

        [HttpGet]
        public IActionResult GetStudentsByCourse(int courseId)
        {
            var students = _db.AssignStudents
                .Where(x => x.CourseId == courseId)
                .Include(x => x.Student)
                .Select(x => new
                {
                    x.Student.StudentId,
                    x.Student.RollNo,
                    x.Student.FullName
                })
                .ToList();

            return Json(students);
        }

        [HttpPost]
        public IActionResult MarkAttendance([FromBody] JsonElement data)
        {
            int courseId = data.GetProperty("courseId").ValueKind == JsonValueKind.Number
                ? data.GetProperty("courseId").GetInt32()
                : int.Parse(data.GetProperty("courseId").GetString()!);

            DateTime date = data.GetProperty("date").ValueKind == JsonValueKind.String
                ? DateTime.Parse(data.GetProperty("date").GetString()!)
                : data.GetProperty("date").GetDateTime();

            var presentStudents = data.GetProperty("presentStudents")
                .EnumerateArray()
                .Select(x =>
                    x.ValueKind == JsonValueKind.Number
                        ? x.GetInt32()
                        : int.Parse(x.GetString()!)
                )
                .ToList();

            int teacherId = GetTeacherId();

            var assignedStudents = _db.AssignStudents
                .Where(x => x.CourseId == courseId)
                .Select(x => x.StudentId)
                .ToList();

            foreach (var studentId in assignedStudents)
            {
                bool isPresent = presentStudents.Contains(studentId);

                bool alreadyMarked = _db.Attendances.Any(a =>
                    a.CourseId == courseId &&
                    a.StudentId == studentId &&
                    a.Date == DateOnly.FromDateTime(date));

                if (!alreadyMarked)
                {
                    _db.Attendances.Add(new Attendance
                    {
                        CourseId = courseId,
                        StudentId = studentId,
                        TeacherId = teacherId,
                        Date = DateOnly.FromDateTime(date),
                        IsPresent = isPresent
                    });
                }
            }

            _db.SaveChanges();

            return Ok(new { message = "Attendance saved successfully" });
        }


        public IActionResult Attendance()
        {
            int teacherId = GetTeacherId();

            var attendance = _db.Attendances
                .Where(x => x.TeacherId == teacherId)
                .Include(x => x.Student)
                .Include(x => x.Course)
                .OrderByDescending(x => x.Date)
                .ToList();

            return View(attendance);
        }

        public IActionResult Report(int courseId)
        {
            var report = _db.Attendances
                .Where(x => x.CourseId == courseId)
                .GroupBy(x => x.Student)
                .Select(g => new
                {
                    Student = g.Key.FullName,
                    Present = g.Count(x => x.IsPresent),
                    Total = g.Count(),
                    Percentage = (double)g.Count(x => x.IsPresent) / g.Count() * 100
                })
                .ToList();

            return View(report);
        }

        public IActionResult Timetable()
        {
            int teacherId = GetTeacherId();

            var timetable = _db.AssignTeachers
                .Where(x => x.TeacherId == teacherId)
                .Include(x => x.Course)
                .ToList();

            return View(timetable);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string newPassword)
        {
            int userId = int.Parse(User.FindFirst("UserId")!.Value);

            var user = _db.Users.Find(userId);
            if (user == null) return Unauthorized();

            user.PasswordHash = newPassword; 
            user.IsFirstLogin = false;

            _db.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        private int GetTeacherId()
        {
            int userId = int.Parse(User.FindFirst("UserId")!.Value);

            return _db.Teachers
                .Where(t => t.UserId == userId)
                .Select(t => t.TeacherId)
                .First();
        }
    }
}
