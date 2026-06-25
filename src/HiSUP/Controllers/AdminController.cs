using HiSUP.Data;
using HiSUP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HiSUP.Controllers
{
    public class AdminController : Controller
    {
        private readonly HiSUPContext _context;

        public AdminController(HiSUPContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalStudents = await _context.Students.CountAsync();
            ViewBag.TotalFaculty = await _context.Faculty.CountAsync();
            ViewBag.TotalCourses = await _context.Courses.CountAsync();
            ViewBag.TotalEnrollments = await _context.Enrollments.CountAsync();

            return View();
        }

        public async Task<IActionResult> Students()
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();
            ViewBag.Programs = await _context.Programs.ToListAsync();

            var students = await _context.Students.ToListAsync();

            return View(students);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(Student student)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(student.RollNo) ||
                    string.IsNullOrWhiteSpace(student.Name) ||
                    string.IsNullOrWhiteSpace(student.Email) ||
                    string.IsNullOrWhiteSpace(student.Password))
                {
                    TempData["Error"] = "Please fill all required fields.";
                    return RedirectToAction(nameof(Students));
                }

                bool rollExists = await _context.Students
                    .AnyAsync(s => s.RollNo == student.RollNo);

                if (rollExists)
                {
                    TempData["Error"] = "Roll No already exists!";
                    return RedirectToAction(nameof(Students));
                }

                bool emailExists = await _context.Students
                    .AnyAsync(s => s.Email == student.Email);

                if (emailExists)
                {
                    TempData["Error"] = "Email already exists!";
                    return RedirectToAction(nameof(Students));
                }

                student.EnrollmentDate = DateTime.Now;
                student.Status = "Active";
                student.CGPA = 0;

                var program = await _context.Programs
                    .FirstOrDefaultAsync(p => p.ProgramID == student.ProgramID);

                if (program == null)
                {
                    TempData["Error"] = "Please select a valid program.";
                    return RedirectToAction(nameof(Students));
                }

                student.ProgramName = program.ProgramCode;
                student.DepartmentID = program.DepartmentID;

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Student added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Student add failed: "
                    + ex.Message
                    + " | INNER: "
                    + ex.InnerException?.Message;
            }

            return RedirectToAction(nameof(Students));
        }

        public async Task<IActionResult> ViewStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        public async Task<IActionResult> EditStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditStudent(int id, Student student)
        {
            if (id != student.StudentID)
            {
                return NotFound();
            }

            try
            {
                bool rollExists = await _context.Students
                    .AnyAsync(s => s.RollNo == student.RollNo && s.StudentID != student.StudentID);

                if (rollExists)
                {
                    TempData["Error"] = "Roll No already exists!";
                    return RedirectToAction(nameof(Students));
                }

                bool emailExists = await _context.Students
                    .AnyAsync(s => s.Email == student.Email && s.StudentID != student.StudentID);

                if (emailExists)
                {
                    TempData["Error"] = "Email already exists!";
                    return RedirectToAction(nameof(Students));
                }

                int rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    @"UPDATE Students
                      SET RollNo = {0},
                          Name = {1},
                          ProgramName = {2},
                          Batch = {3},
                          Section = {4},
                          Email = {5},
                          Password = {6},
                          CNIC = {7},
                          Phone = {8},
                          Status = {9}
                      WHERE StudentID = {10}",
                    student.RollNo ?? "",
                    student.Name ?? "",
                    student.ProgramName ?? "",
                    student.Batch ?? "",
                    student.Section ?? "",
                    student.Email ?? "",
                    student.Password ?? "",
                    student.CNIC ?? "",
                    student.Phone ?? "",
                    student.Status ?? "Active",
                    student.StudentID);

                if (rowsAffected > 0)
                {
                    TempData["Success"] = "Student updated successfully!";
                }
                else
                {
                    TempData["Error"] = "Student not found!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Update failed: " + ex.Message;
            }

            return RedirectToAction(nameof(Students));
        }

        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                int rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM Students WHERE StudentID = {0}", id);

                if (rowsAffected > 0)
                {
                    TempData["Success"] = "Student deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Student not found!";
                }
            }
            catch (SqlException ex)
            {
                if (ex.Message.Contains("REFERENCE constraint"))
                {
                    TempData["Error"] = "Cannot delete student because they are enrolled in courses. Please remove enrollments first.";
                }
                else
                {
                    TempData["Error"] = "Delete failed: " + ex.Message;
                }
            }

            return RedirectToAction(nameof(Students));
        }

        public async Task<IActionResult> Faculty()
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();

            var faculty = await _context.Faculty
                .OrderBy(f => f.FacultyCode)
                .ToListAsync();

            return View(faculty);
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> AddFaculty(Faculty faculty)
        {
            try
            {
                bool codeExists = await _context.Faculty
                    .AnyAsync(f => f.FacultyCode == faculty.FacultyCode);

                if (codeExists)
                {
                    TempData["Error"] = "Faculty Code already exists!";
                    return RedirectToAction(nameof(Faculty));
                }

                bool emailExists = await _context.Faculty
                    .AnyAsync(f => f.Email == faculty.Email);

                if (emailExists)
                {
                    TempData["Error"] = "Email already exists!";
                    return RedirectToAction(nameof(Faculty));
                }

                var department = await _context.Departments
                    .FindAsync(faculty.DepartmentID);

                if (department == null)
                {
                    TempData["Error"] = "Please select a valid department.";
                    return RedirectToAction(nameof(Faculty));
                }

                faculty.DepartmentName = department.DepartmentName;
                faculty.HireDate = DateTime.Now;
                faculty.Status = "Active";

                _context.Faculty.Add(faculty);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Faculty added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Faculty add failed: "
                    + ex.Message
                    + " | INNER: "
                    + ex.InnerException?.Message;
            }

            return RedirectToAction(nameof(Faculty));
        }

        public async Task<IActionResult> Courses()
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();

            var courses = await _context.Courses
                .OrderBy(c => c.CourseCode)
                .ToListAsync();

            return View(courses);
        }

        [HttpPost]
        public async Task<IActionResult> AddCourse(Course course)
        {
            try
            {
                bool exists = await _context.Courses
                    .AnyAsync(c => c.CourseCode == course.CourseCode);

                if (exists)
                {
                    TempData["Error"] = "Course code already exists!";
                    return RedirectToAction(nameof(Courses));
                }

                var department = await _context.Departments.FindAsync(course.DepartmentID);

                if (department == null)
                {
                    TempData["Error"] = "Please select a valid department.";
                    return RedirectToAction(nameof(Courses));
                }

                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Course added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Course add failed: " + ex.Message + " | INNER: " + ex.InnerException?.Message;
            }

            return RedirectToAction(nameof(Courses));
        }

        public async Task<IActionResult> ViewCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            ViewBag.Departments = await _context.Departments.ToListAsync();

            return View(course);
        }

        public async Task<IActionResult> EditCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            ViewBag.Departments = await _context.Departments.ToListAsync();

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCourse(int id, Course course)
        {
            if (id != course.CourseID)
            {
                return NotFound();
            }

            try
            {
                bool exists = await _context.Courses
                    .AnyAsync(c => c.CourseCode == course.CourseCode && c.CourseID != course.CourseID);

                if (exists)
                {
                    TempData["Error"] = "Course code already exists!";
                    return RedirectToAction(nameof(Courses));
                }

                int rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    @"UPDATE Courses
              SET CourseCode = {0},
                  CourseName = {1},
                  CreditHours = {2},
                  DepartmentID = {3}
              WHERE CourseID = {4}",
                    course.CourseCode ?? "",
                    course.CourseName ?? "",
                    course.CreditHours,
                    course.DepartmentID,
                    course.CourseID);

                TempData["Success"] = rowsAffected > 0
                    ? "Course updated successfully!"
                    : "Course not found!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Course update failed: " + ex.Message;
            }

            return RedirectToAction(nameof(Courses));
        }

        public async Task<IActionResult> DeleteCourse(int id)
        {
            try
            {
                int rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM Courses WHERE CourseID = {0}", id);

                TempData["Success"] = rowsAffected > 0
                    ? "Course deleted successfully!"
                    : "Course not found!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Delete failed. This course may be linked with sections/enrollments. " + ex.Message;
            }

            return RedirectToAction(nameof(Courses));
        }
        public async Task<IActionResult> Sections()
        {
            ViewBag.Courses = await _context.Courses.ToListAsync();
            ViewBag.Faculty = await _context.Faculty.ToListAsync();

            var sections = await _context.Sections
                .OrderBy(s => s.SectionCode)
                .ToListAsync();

            return View(sections);
        }

        [HttpPost]
        public async Task<IActionResult> AddSection(HiSUP.Models.Section section)
        {
            try
            {
                bool exists = await _context.Sections
                    .AnyAsync(s => s.SectionCode == section.SectionCode);

                if (exists)
                {
                    TempData["Error"] = "Section code already exists!";
                    return RedirectToAction(nameof(Sections));
                }

                section.EnrolledCount = 0;

                _context.Sections.Add(section);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Section added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Section add failed: " + ex.Message + " | INNER: " + ex.InnerException?.Message;
            }

            return RedirectToAction(nameof(Sections));
        }
        public async Task<IActionResult> ViewSection(int id)
        {
            var section = await _context.Sections.FindAsync(id);

            if (section == null)
            {
                return NotFound();
            }

            ViewBag.Courses = await _context.Courses.ToListAsync();
            ViewBag.Faculty = await _context.Faculty.ToListAsync();

            return View(section);
        }

        public async Task<IActionResult> EditSection(int id)
        {
            ViewBag.Courses = await _context.Courses.ToListAsync();
            ViewBag.Faculty = await _context.Faculty.ToListAsync();

            var section = await _context.Sections.FindAsync(id);

            if (section == null)
                return NotFound();

            return View(section);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSection(int id, HiSUP.Models.Section section)
        {
            if (id != section.SectionID)
                return NotFound();

            try
            {
                int rows = await _context.Database.ExecuteSqlRawAsync(
                    @"UPDATE Sections
              SET CourseID = {0},
                  FacultyID = {1},
                  SectionCode = {2},
                  Semester = {3},
                  Year = {4},
                  Capacity = {5},
                  EnrolledCount = {6}
              WHERE SectionID = {7}",
                    section.CourseID,
                    section.FacultyID,
                    section.SectionCode ?? "",
                    section.Semester ?? "",
                    section.Year ?? 0,
                    section.Capacity ?? 0,
                    section.EnrolledCount ?? 0,
                    section.SectionID);

                TempData["Success"] = rows > 0 ? "Section updated successfully!" : "Section not found!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Section update failed: " + ex.Message;
            }

            return RedirectToAction(nameof(Sections));
        }

        public async Task<IActionResult> DeleteSection(int id)
        {
            try
            {
                int rows = await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM Sections WHERE SectionID = {0}", id);

                TempData["Success"] = rows > 0 ? "Section deleted successfully!" : "Section not found!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Delete failed. This section may be linked with enrollments. " + ex.Message;
            }

            return RedirectToAction(nameof(Sections));
        }
        public async Task<IActionResult> Enrollments()
        {
            ViewBag.Students = await _context.Students.ToListAsync();
            ViewBag.Sections = await _context.Sections.ToListAsync();
            ViewBag.Courses = await _context.Courses.ToListAsync();

            var enrollments = await _context.Enrollments
                .OrderByDescending(e => e.EnrollmentDate)
                .ToListAsync();

            return View(enrollments);
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> AddEnrollment(Enrollment enrollment)
        {
            try
            {
                bool exists = await _context.Enrollments.AnyAsync(e =>
                    e.StudentID == enrollment.StudentID &&
                    e.SectionID == enrollment.SectionID &&
                    e.Status == "Active");

                if (exists)
                {
                    TempData["Error"] = "This student is already enrolled in this section.";
                    return RedirectToAction(nameof(Enrollments));
                }

                var section = await _context.Sections.FindAsync(enrollment.SectionID);

                if (section == null)
                {
                    TempData["Error"] = "Please select a valid section.";
                    return RedirectToAction(nameof(Enrollments));
                }

                if ((section.EnrolledCount ?? 0) >= (section.Capacity ?? 0))
                {
                    TempData["Error"] = "Section capacity is full.";
                    return RedirectToAction(nameof(Enrollments));
                }

                enrollment.EnrollmentDate = DateTime.Now;
                enrollment.Status = "Active";

                _context.Enrollments.Add(enrollment);

                section.EnrolledCount = (section.EnrolledCount ?? 0) + 1;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Student enrolled successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Enrollment failed: "
                    + ex.Message
                    + " | INNER: "
                    + ex.InnerException?.Message;
            }

            return RedirectToAction(nameof(Enrollments));
        }

        public async Task<IActionResult> ViewEnrollment(int id)
        {
            ViewBag.Students = await _context.Students.ToListAsync();
            ViewBag.Sections = await _context.Sections.ToListAsync();
            ViewBag.Courses = await _context.Courses.ToListAsync();

            var enrollment = await _context.Enrollments.FindAsync(id);

            if (enrollment == null)
                return NotFound();

            return View(enrollment);
        }

        public async Task<IActionResult> DropEnrollment(int id)
        {
            try
            {
                var enrollment = await _context.Enrollments.FindAsync(id);

                if (enrollment == null)
                {
                    TempData["Error"] = "Enrollment not found.";
                    return RedirectToAction(nameof(Enrollments));
                }

                if (enrollment.Status != "Dropped")
                {
                    enrollment.Status = "Dropped";

                    var section = await _context.Sections.FindAsync(enrollment.SectionID);

                    if (section != null && (section.EnrolledCount ?? 0) > 0)
                    {
                        section.EnrolledCount = section.EnrolledCount - 1;
                    }

                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = "Enrollment dropped successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Drop failed: " + ex.Message;
            }

            return RedirectToAction(nameof(Enrollments));
        }

        public async Task<IActionResult> CourseList()
        {
            var courses = await _context.Courses.ToListAsync();
            return View(courses);
        }

        public async Task<IActionResult> CourseDetails(int id)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseID == id);

            if (course == null)
            {
                return NotFound();
            }

            var sections = await (from sec in _context.Sections
                                  where sec.CourseID == id
                                  select new
                                  {
                                      sec.SectionCode,
                                      sec.Semester,
                                      sec.Year,
                                      sec.EnrolledCount,
                                      sec.Capacity
                                  }).ToListAsync();

            ViewBag.Sections = sections;
            return View(course);
        }

        public async Task<IActionResult> ViewFaculty(int id)
        {
            var faculty = await _context.Faculty.FindAsync(id);

            if (faculty == null)
            {
                return NotFound();
            }

            return View(faculty);
        }

        public async Task<IActionResult> EditFaculty(int id)
        {
            var faculty = await _context.Faculty.FindAsync(id);

            if (faculty == null)
            {
                return NotFound();
            }

            return View(faculty);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFaculty(int id, Faculty faculty)
        {
            if (id != faculty.FacultyID)
            {
                return NotFound();
            }

            try
            {
                int rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    @"UPDATE Faculty
              SET FacultyCode = {0},
                  Name = {1},
                  DepartmentName = {2},
                  Designation = {3},
                  Email = {4},
                  Password = {5},
                  Phone = {6},
                  CNIC = {7},
                  Status = {8}
              WHERE FacultyID = {9}",
                    faculty.FacultyCode ?? "",
                    faculty.Name ?? "",
                    faculty.DepartmentName ?? "",
                    faculty.Designation ?? "",
                    faculty.Email ?? "",
                    faculty.Password ?? "",
                    faculty.Phone ?? "",
                    faculty.CNIC ?? "",
                    faculty.Status ?? "Active",
                    faculty.FacultyID);

                TempData["Success"] = rowsAffected > 0 ? "Faculty updated successfully!" : "Faculty not found!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Update failed: " + ex.Message;
            }

            return RedirectToAction(nameof(Faculty));
        }

        public async Task<IActionResult> DeleteFaculty(int id)
        {
            try
            {
                int rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM Faculty WHERE FacultyID = {0}", id);

                TempData["Success"] = rowsAffected > 0 ? "Faculty deleted successfully!" : "Faculty not found!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Delete failed: " + ex.Message;
            }

            return RedirectToAction(nameof(Faculty));
        }

        // GET: Admin/Departments
        public async Task<IActionResult> Departments()
        {
            var departments = await _context.Departments
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();

            return View(departments);
        }

        [HttpPost]
        public async Task<IActionResult> AddDepartment(Department department)
        {
            try
            {
                bool codeExists = await _context.Departments
                    .AnyAsync(d => d.DepartmentCode == department.DepartmentCode);

                if (codeExists)
                {
                    TempData["Error"] = "Department code already exists!";
                    return RedirectToAction(nameof(Departments));
                }

                department.CreatedDate = DateTime.Now;

                _context.Departments.Add(department);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Department added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Department add failed: " + ex.Message;
            }

            return RedirectToAction(nameof(Departments));
        }

        public async Task<IActionResult> EditDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);

            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDepartment(int id, Department department)
        {
            if (id != department.DepartmentID)
            {
                return NotFound();
            }

            try
            {
                bool codeExists = await _context.Departments
                    .AnyAsync(d => d.DepartmentCode == department.DepartmentCode && d.DepartmentID != department.DepartmentID);

                if (codeExists)
                {
                    TempData["Error"] = "Department code already exists!";
                    return RedirectToAction(nameof(Departments));
                }

                int rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    @"UPDATE Departments
              SET DepartmentName = {0},
                  DepartmentCode = {1},
                  Location = {2}
              WHERE DepartmentID = {3}",
                    department.DepartmentName ?? "",
                    department.DepartmentCode ?? "",
                    department.Location ?? "",
                    department.DepartmentID);

                TempData["Success"] = rowsAffected > 0 ? "Department updated successfully!" : "Department not found!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Department update failed: " + ex.Message;
            }

            return RedirectToAction(nameof(Departments));
        }

        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                int rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM Departments WHERE DepartmentID = {0}", id);

                TempData["Success"] = rowsAffected > 0 ? "Department deleted successfully!" : "Department not found!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Delete failed. This department may be linked with programs/students/faculty. " + ex.Message;
            }

            return RedirectToAction(nameof(Departments));
        }

        public async Task<IActionResult> Programs()
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();

            var programs = await _context.Programs.ToListAsync();

            return View(programs);
        }

        [HttpPost]
        public async Task<IActionResult> AddProgram(DegreeProgram program)
        {
            try
            {
                bool exists = await _context.Programs
                    .AnyAsync(p => p.ProgramCode == program.ProgramCode);

                if (exists)
                {
                    TempData["Error"] = "Program code already exists!";
                    return RedirectToAction(nameof(Programs));
                }

                if (program.DepartmentID == 0)
                    program.DepartmentID = 1;

                _context.Programs.Add(program);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Program added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Program add failed: " + ex.Message + " | INNER: " + ex.InnerException?.Message;
            }

            return RedirectToAction(nameof(Programs));
        }
        public async Task<IActionResult> EditProgram(int id)
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();

            var program = await _context.Programs.FindAsync(id);

            if (program == null)
            {
                return NotFound();
            }

            return View(program);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProgram(int id, DegreeProgram program)
        {
            if (id != program.ProgramID)
            {
                return NotFound();
            }

            try
            {
                bool codeExists = await _context.Programs
                    .AnyAsync(p => p.ProgramCode == program.ProgramCode && p.ProgramID != program.ProgramID);

                if (codeExists)
                {
                    TempData["Error"] = "Program code already exists!";
                    return RedirectToAction(nameof(Programs));
                }

                int rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    @"UPDATE Programs
              SET ProgramCode = {0},
                  ProgramName = {1},
                  DepartmentID = {2},
                  DurationYears = {3}
              WHERE ProgramID = {4}",
                    program.ProgramCode ?? "",
                    program.ProgramName ?? "",
                    program.DepartmentID,
                    program.DurationYears ?? 0,
                    program.ProgramID);

                TempData["Success"] = rowsAffected > 0
                    ? "Program updated successfully!"
                    : "Program not found!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Program update failed: " + ex.Message;
            }

            return RedirectToAction(nameof(Programs));
        }

        public async Task<IActionResult> DeleteProgram(int id)
        {
            try
            {
                int rows = await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM Programs WHERE ProgramID = {0}", id);

                TempData["Success"] = rows > 0 ? "Program deleted successfully!" : "Program not found!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Delete failed: " + ex.Message;
            }

            return RedirectToAction(nameof(Programs));
        }
    

public async Task<IActionResult> FeeManagement()
        {
            decimal totalFee = 150000;

            var payments = await _context.FeePayments
                .GroupBy(f => f.StudentID)
                .Select(g => new
                {
                    StudentID = g.Key,
                    Paid = g.Sum(x => x.AmountPaid)
                })
                .ToListAsync();

            var students = await _context.Students.ToListAsync();

            var data = students.Select(s =>
            {
                decimal paid = payments
                    .FirstOrDefault(p => p.StudentID == s.StudentID)?.Paid ?? 0;

                return new
                {
                    s.StudentID,
                    s.RollNo,
                    s.Name,
                    s.ProgramName,
                    s.Section,
                    TotalFee = totalFee,
                    Paid = paid,
                    Due = totalFee - paid,
                    Status = paid == 0 ? "Pending" : paid < totalFee ? "Partial" : "Paid"
                };
            }).ToList();

            ViewBag.TotalFee = totalFee;
            return View(data);
        }
    }
}