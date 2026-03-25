using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AMS.Models;
using System.Security.Claims;

namespace AMS.Controllers
{
    [Authorize(Roles = "1")] 
    public class AdminController : Controller
    {
        private readonly AttendanceDbContext _db;

        public AdminController(AttendanceDbContext db)
        {
            _db = db;
        }

        public IActionResult Dashboard()
        {
            ViewBag.TotalStudents = _db.Students.Count();
            ViewBag.TotalTeachers = _db.Teachers.Count();
            ViewBag.TotalCourses = _db.Courses.Count();
            ViewBag.TotalSections = _db.Sections.Count();

            return View();
        }


        [HttpGet]
        public IActionResult Students()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _db.Students
                .Include(s => s.User)
                .Select(s => new
                {
                    s.StudentId,
                    s.FullName,
                    s.RollNo,
                    s.RegistrationNo,
                    s.IsActive,
                    Username = s.User.Username
                })
                .ToListAsync();

            return Json(students);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(string fullName, string rollNo, string regNo, string username)
        {
            if (_db.Users.Any(x => x.Username == username))
                return Json(new { success = false, message = "Username already exists." });

            var user = new User
            {
                Username = username,
                PasswordHash = "123", 
                RoleId = 3,
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var student = new Student
            {
                FullName = fullName,
                RollNo = rollNo,
                RegistrationNo = regNo,
                UserId = user.UserId,
                IsActive = true
            };

            _db.Students.Add(student);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Student added successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> EditStudent(int studentId, string fullName, string rollNo, string regNo)
        {
            var student = await _db.Students.FindAsync(studentId);
            if (student == null)
                return Json(new { success = false, message = "Student not found." });

            student.FullName = fullName;
            student.RollNo = rollNo;
            student.RegistrationNo = regNo;

            await _db.SaveChangesAsync();
            return Json(new { success = true, message = "Student updated successfully." });
        }



        [HttpGet]
        public IActionResult EditStudent()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStudent(int studentId)
        {
            var student = await _db.Students.FindAsync(studentId);
            if (student == null)
                return Json(new { success = false, message = "Student not found." });

            _db.Students.Remove(student);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Student deleted successfully." });
        }

        [HttpGet]
        public IActionResult Teachers()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _db.Teachers
                .Include(t => t.User)
                .Select(t => new
                {
                    t.TeacherId,
                    t.FullName,
                    t.Email,
                    t.IsActive,
                    Username = t.User.Username
                })
                .ToListAsync();

            return Json(teachers);
        }

        [HttpPost]
        public async Task<IActionResult> AddTeacher(string fullName, string email, string username)
        {
            if (_db.Users.Any(x => x.Username == username))
                return Json(new { success = false, message = "Username already exists." });

            var user = new User
            {
                Username = username,
                PasswordHash = "123", 
                RoleId = 2,
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var teacher = new Teacher
            {
                FullName = fullName,
                Email = email,
                UserId = user.UserId,
                IsActive = true
            };

            _db.Teachers.Add(teacher);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Teacher added successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> EditTeacher(int teacherId, string fullName, string email)
        {
            var teacher = await _db.Teachers.FindAsync(teacherId);
            if (teacher == null)
                return Json(new { success = false, message = "Teacher not found." });

            teacher.FullName = fullName;
            teacher.Email = email;

            await _db.SaveChangesAsync();
            return Json(new { success = true, message = "Teacher updated successfully." });
        }

        [HttpGet]
        public IActionResult EditTeacher()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTeacher(int teacherId)
        {
            var teacher = await _db.Teachers.FindAsync(teacherId);
            if (teacher == null)
                return Json(new { success = false, message = "Teacher not found." });

            _db.Teachers.Remove(teacher);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Teacher deleted successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> AssignStudentToSection(int studentId, int sectionId)
        {
            var exists = await _db.StudentSections
                .AnyAsync(x => x.StudentId == studentId && x.SectionId == sectionId);

            if (exists)
                return Json(new { success = false, message = "Student already assigned to this section." });

            var assignment = new StudentSection
            {
                StudentId = studentId,
                SectionId = sectionId
            };

            _db.StudentSections.Add(assignment);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Student assigned to section successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetAssignedStudentSections()
        {
            var data = await _db.StudentSections
                .Include(ss => ss.Student)
                .Include(ss => ss.Section)
                .Select(ss => new
                {
                    ss.Student.FullName,
                    ss.Section.SectionName
                })
                .ToListAsync();

            return Json(data);
        }

        [HttpGet]
        public IActionResult AssignStudentSection()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStudentSectionAssignment(int studentId, int sectionId)
        {
            var assignment = await _db.StudentSections
                .FirstOrDefaultAsync(x => x.StudentId == studentId && x.SectionId == sectionId);
            if (assignment == null)
                return Json(new { success = false, message = "Assignment not found." });

            _db.StudentSections.Remove(assignment);
            await _db.SaveChangesAsync();
            return Json(new { success = true, message = "Assignment deleted successfully." });
        }




        [HttpGet]
        public async Task<IActionResult> GetAssignedSectionSessions()
        {
            var data = await _db.Sections
                .Include(s => s.Session)
                .Where(s => s.SessionId != null)
                .Select(s => new
                {
                    s.SectionName,
                    s.Session.SessionName
                })
                .ToListAsync();

            return Json(data);
        }



        [HttpPost]
        public async Task<IActionResult> AssignSectionToSession(int sectionId, int sessionId)
        {
            var section = await _db.Sections.FindAsync(sectionId);
            if (section == null)
                return Json(new { success = false, message = "Section not found." });

            section.SessionId = sessionId;
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Section assigned to session successfully." });
        }


        [HttpGet]
        public IActionResult AssignSectionSession()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSectionSessionAssignment(int sectionId, int sessionId)
        {
            var section = await _db.Sections
                .FirstOrDefaultAsync(s => s.SectionId == sectionId && s.SessionId == sessionId);
            if (section == null)
                return Json(new { success = false, message = "Assignment not found." });

            section.SessionId = null;
            await _db.SaveChangesAsync();
            return Json(new { success = true, message = "Assignment deleted successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> AssignCourseToStudent(int studentId, int courseId)
        {
            if (_db.StudentCourses.Any(x => x.StudentId == studentId && x.CourseId == courseId))
                return Json(new { success = false, message = "Already assigned." });

            _db.StudentCourses.Add(new StudentCourse
            {
                StudentId = studentId,
                CourseId = courseId
            });

            await _db.SaveChangesAsync();
            return Json(new { success = true, message = "Course assigned successfully." });
        }

        [HttpGet]
        public IActionResult AssignCourseStudent()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> GetAssignedCoursesStudents()
        {
            var data = await _db.StudentCourses
                .Include(sc => sc.Student)
                .Include(sc => sc.Course)
                .Select(sc => new
                {
                    sc.Student.FullName,
                    sc.Course.CourseName,
                    sc.Course.CourseCode
                })
                .ToListAsync();

            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> AssignCourseToTeacher(int teacherId, int courseId)
        {
            if (_db.TeacherCourses.Any(x => x.TeacherId == teacherId && x.CourseId == courseId))
                return Json(new { success = false, message = "Already assigned." });

            _db.TeacherCourses.Add(new TeacherCourse
            {
                TeacherId = teacherId,
                CourseId = courseId
            });

            await _db.SaveChangesAsync();
            return Json(new { success = true, message = "Course assigned successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetAssignedCoursesTeachers()
        {
            var data = await _db.TeacherCourses
                .Include(tc => tc.Teacher)
                .Include(tc => tc.Course)
                .Select(tc => new
                {
                    tc.Teacher.FullName,
                    tc.Course.CourseName
                })
                .ToListAsync();

            return Json(data);
        }

        [HttpGet]
        public IActionResult AssignCourseTeacher()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTeacherCourseAssignment(int teacherId, int courseId)
        {
            var assignment = await _db.TeacherCourses
                .FirstOrDefaultAsync(x => x.TeacherId == teacherId && x.CourseId == courseId);
            if (assignment == null)
                return Json(new { success = false, message = "Assignment not found." });

            _db.TeacherCourses.Remove(assignment);
            await _db.SaveChangesAsync();
            return Json(new { success = true, message = "Assignment deleted successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _db.Students
                .Where(x => x.IsActive == true)
                .Select(x => new
                {
                    x.StudentId,
                    x.FullName,
                    x.RollNo
                })
                .ToListAsync();

            return Json(students);
        }

        [HttpGet]
        public async Task<IActionResult> GetTeachers()
        {
            var teachers = await _db.Teachers
                .Where(x => x.IsActive == true)
                .Select(x => new
                {
                    x.TeacherId,
                    x.FullName,
                    x.Email
                })
                .ToListAsync();

            return Json(teachers);
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _db.Courses
                .Select(x => new
                {
                    x.CourseId,
                    x.CourseName,
                    x.CourseCode
                })
                .ToListAsync();

            return Json(courses);
        }

        [HttpGet]
        public async Task<IActionResult> GetSections()
        {
            var sections = await _db.Sections
                .Select(x => new
                {
                    x.SectionId,
                    x.SectionName
                })
                .ToListAsync();

            return Json(sections);
        }

        [HttpGet]
        public async Task<IActionResult> GetSessions()
        {
            var sessions = await _db.Sessions
                .Select(x => new
                {
                    x.SessionId,
                    x.SessionName
                })
                .ToListAsync();

            return Json(sessions);
        }

        [HttpPost]
        public async Task<IActionResult> AddCourse(string courseName, string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseName) || string.IsNullOrWhiteSpace(courseCode))
                return Json(new { success = false, message = "All fields are required." });

            if (_db.Courses.Any(c => c.CourseCode == courseCode))
                return Json(new { success = false, message = "Course code already exists." });

            var course = new Course
            {
                CourseName = courseName,
                CourseCode = courseCode
            };
            _db.Courses.Add(course);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Course added successfully." });
        }

        [HttpGet]
        public IActionResult Courses()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EditCourse(int courseId, string courseName, string courseCode)
        {
            var course = await _db.Courses.FindAsync(courseId);
            if (course == null)
                return Json(new { success = false, message = "Course not found." });

            course.CourseName = courseName;
            course.CourseCode = courseCode;
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Course updated successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCourse(int courseId)
        {
            var course = await _db.Courses.FindAsync(courseId);
            if (course == null)
                return Json(new { success = false, message = "Course not found." });

            _db.Courses.Remove(course);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Course deleted successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStudentCourseAssignment(int studentId, int courseId)
        {
            var assignment = await _db.StudentCourses
                .FirstOrDefaultAsync(x => x.StudentId == studentId && x.CourseId == courseId);
            if (assignment == null) return Json(new { success = false, message = "Assignment not found." });

            _db.StudentCourses.Remove(assignment);
            await _db.SaveChangesAsync();
            return Json(new { success = true, message = "Assignment deleted successfully." });
        }


        

    }
}
