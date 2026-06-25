using HiSUP.Data;
using HiSUP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HiSUP.Controllers
{
    public class FacultyController : Controller
    {
        private readonly HiSUPContext _context;

        public FacultyController(HiSUPContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard(int id)
        {
            var faculty = await _context.Faculty.FindAsync(id);

            if (faculty == null)
                return NotFound();

            var sections = await (from sec in _context.Sections
                                  join c in _context.Courses on sec.CourseID equals c.CourseID
                                  where sec.FacultyID == id
                                  select new
                                  {
                                      sec.SectionID,
                                      c.CourseCode,
                                      c.CourseName,
                                      sec.SectionCode,
                                      sec.Semester,
                                      sec.Year,
                                      sec.EnrolledCount
                                  }).ToListAsync();

            ViewBag.Sections = sections;
            return View(faculty);
        }

        [HttpGet]
        public async Task<IActionResult> Profile(int id)
        {
            var faculty = await _context.Faculty
                .FirstOrDefaultAsync(f => f.FacultyID == id);

            if (faculty == null)
                return NotFound();

            var courses = await (from sec in _context.Sections
                                 join c in _context.Courses on sec.CourseID equals c.CourseID
                                 where sec.FacultyID == id
                                 select new
                                 {
                                     c.CourseCode,
                                     c.CourseName,
                                     sec.SectionCode,
                                     sec.Semester,
                                     sec.Year
                                 }).ToListAsync();

            ViewBag.Courses = courses;
            return View(faculty);
        }

        [HttpGet]
        public async Task<IActionResult> SectionStudents(int facultyId, int sectionId)
        {
            ViewBag.FacultyId = facultyId;
            ViewBag.SectionId = sectionId;

            var section = await _context.Sections.FindAsync(sectionId);
            ViewBag.SectionCode = section?.SectionCode;

            var students = await (from e in _context.Enrollments
                                  join s in _context.Students on e.StudentID equals s.StudentID
                                  where e.SectionID == sectionId && e.Status == "Active"
                                  select s).ToListAsync();

            return View(students);
        }

        [HttpGet]
        public async Task<IActionResult> MarkAttendance(int facultyId, int sectionId)
        {
            ViewBag.FacultyId = facultyId;
            ViewBag.SectionId = sectionId;

            var students = await (from e in _context.Enrollments
                                  join s in _context.Students on e.StudentID equals s.StudentID
                                  where e.SectionID == sectionId && e.Status == "Active"
                                  select s).ToListAsync();

            return View(students);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAttendance(int studentId, int sectionId, string status, DateTime date, int facultyId)
        {
            try
            {
                using (var connection = new SqlConnection(_context.Database.GetConnectionString()))
                {
                    await connection.OpenAsync();

                    using (var command = new SqlCommand("MarkAttendance", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@StudentID", studentId);
                        command.Parameters.AddWithValue("@SectionID", sectionId);
                        command.Parameters.AddWithValue("@AttendanceDate", date);
                        command.Parameters.AddWithValue("@Status", status);

                        await command.ExecuteNonQueryAsync();
                    }
                }

                TempData["Success"] = "Attendance marked successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
            }

            return RedirectToAction("MarkAttendance", new { facultyId, sectionId });
        }

        [HttpGet]
        public async Task<IActionResult> EnterGrades(int facultyId, int sectionId)
        {
            ViewBag.FacultyId = facultyId;
            ViewBag.SectionId = sectionId;

            var students = await (from e in _context.Enrollments
                                  join s in _context.Students on e.StudentID equals s.StudentID
                                  where e.SectionID == sectionId && e.Status == "Active"
                                  select new
                                  {
                                      s.StudentID,
                                      s.Name,
                                      s.RollNo,
                                      e.EnrollmentID
                                  }).ToListAsync();

            return View(students);
        }

        [HttpGet]
        public async Task<IActionResult> ManageGrades(int enrollmentId, int facultyId, int sectionId)
        {
            ViewBag.FacultyId = facultyId;
            ViewBag.SectionId = sectionId;
            ViewBag.EnrollmentId = enrollmentId;

            var enrollment = await _context.Enrollments.FindAsync(enrollmentId);

            if (enrollment == null)
                return NotFound();

            var student = await _context.Students.FindAsync(enrollment.StudentID);
            ViewBag.Student = student;

            var marks = await _context.AssessmentMarks
                .Where(a => a.EnrollmentID == enrollmentId)
                .OrderBy(a => a.AssessmentType)
                .ThenBy(a => a.AssessmentNo)
                .ToListAsync();

            var final = await _context.FinalGrades
                .FirstOrDefaultAsync(f => f.EnrollmentID == enrollmentId);

            ViewBag.FinalGrade = final;

            return View(marks);
        }

        [HttpPost]
        public async Task<IActionResult> AddAssessment(int enrollmentId, int facultyId, int sectionId, string assessmentType, int? assessmentNo, decimal marksObtained, decimal totalMarks)
        {
            try
            {
                var mark = new AssessmentMark
                {
                    EnrollmentID = enrollmentId,
                    AssessmentType = assessmentType,
                    AssessmentNo = assessmentNo,
                    MarksObtained = marksObtained,
                    TotalMarks = totalMarks,
                    CreatedDate = DateTime.Now
                };

                _context.AssessmentMarks.Add(mark);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Assessment marks added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Marks add failed: " + ex.Message;
            }

            return RedirectToAction("ManageGrades", new { enrollmentId, facultyId, sectionId });
        }

        [HttpPost]
        public async Task<IActionResult> CalculateFinalGrade(int enrollmentId, int facultyId, int sectionId)
        {
            try
            {
                var marks = await _context.AssessmentMarks
                    .Where(a => a.EnrollmentID == enrollmentId)
                    .ToListAsync();

                decimal quizWeighted = CalculateWeighted(marks, "Quiz", 10);
                decimal assignmentWeighted = CalculateWeighted(marks, "Assignment", 10);
                decimal midWeighted = CalculateWeighted(marks, "Mid", 30);
                decimal finalWeighted = CalculateWeighted(marks, "Final", 50);

                decimal total = quizWeighted + assignmentWeighted + midWeighted + finalWeighted;

                string letter = GetGradeLetter(total);
                decimal gpa = GetGPA(total);

                var existing = await _context.FinalGrades
                    .FirstOrDefaultAsync(f => f.EnrollmentID == enrollmentId);

                if (existing == null)
                {
                    existing = new FinalGrade
                    {
                        EnrollmentID = enrollmentId,
                        CreatedDate = DateTime.Now
                    };

                    _context.FinalGrades.Add(existing);
                }

                existing.QuizWeighted = quizWeighted;
                existing.AssignmentWeighted = assignmentWeighted;
                existing.MidWeighted = midWeighted;
                existing.FinalWeighted = finalWeighted;
                existing.TotalMarks = total;
                existing.GradeLetter = letter;
                existing.GPA = gpa;

                await _context.SaveChangesAsync();

                var enrollment = await _context.Enrollments.FindAsync(enrollmentId);

                if (enrollment != null)
                {
                    var allGpas = await (from e in _context.Enrollments
                                         join fg in _context.FinalGrades on e.EnrollmentID equals fg.EnrollmentID
                                         where e.StudentID == enrollment.StudentID
                                         select fg.GPA).ToListAsync();

                    var student = await _context.Students.FindAsync(enrollment.StudentID);

                    if (student != null && allGpas.Any())
                    {
                        decimal cgpa = Math.Round(allGpas.Average(), 2);

                        await _context.Database.ExecuteSqlRawAsync(
                            "UPDATE Students SET CGPA = {0} WHERE StudentID = {1}",
                            cgpa,
                            enrollment.StudentID
                        );
                    }
                }

                TempData["Success"] = "Final grade and CGPA calculated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Calculation failed: " + ex.Message;
            }

            return RedirectToAction("ManageGrades", new { enrollmentId, facultyId, sectionId });
        }

        private decimal CalculateWeighted(List<AssessmentMark> marks, string type, decimal weight)
        {
            var list = marks
                .Where(m => m.AssessmentType == type && m.TotalMarks > 0)
                .ToList();

            if (!list.Any()) return 0;

            decimal percentageAverage = list
                .Average(m => (m.MarksObtained / m.TotalMarks) * 100);

            return Math.Round((percentageAverage * weight) / 100, 2);
        }

        private string GetGradeLetter(decimal total)
        {
            if (total >= 85) return "A";
            if (total >= 80) return "A-";
            if (total >= 75) return "B+";
            if (total >= 70) return "B";
            if (total >= 65) return "B-";
            if (total >= 60) return "C+";
            if (total >= 55) return "C";
            if (total >= 50) return "D";
            return "F";
        }

        private decimal GetGPA(decimal total)
        {
            if (total >= 85) return 4.00m;
            if (total >= 80) return 3.70m;
            if (total >= 75) return 3.30m;
            if (total >= 70) return 3.00m;
            if (total >= 65) return 2.70m;
            if (total >= 60) return 2.30m;
            if (total >= 55) return 2.00m;
            if (total >= 50) return 1.00m;
            return 0.00m;
        }
    }
}