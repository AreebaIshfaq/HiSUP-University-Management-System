using HiSUP.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HiSUP.Controllers
{
    public class FinanceController : Controller
    {
        private readonly HiSUPContext _context;

        public FinanceController(HiSUPContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            decimal totalFeePerStudent = 150000;

            int totalStudents = await _context.Students.CountAsync();

            decimal totalCollected = await _context.FeePayments
                .SumAsync(f => (decimal?)f.AmountPaid) ?? 0;

            decimal totalExpected = totalStudents * totalFeePerStudent;

            ViewBag.TotalStudents = totalStudents;
            ViewBag.TotalExpected = totalExpected;
            ViewBag.TotalCollected = totalCollected;
            ViewBag.PendingDues = totalExpected - totalCollected;

            return View();
        }

        public async Task<IActionResult> FeeRecords()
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
                    Paid = paid
                };
            }).ToList();

            ViewBag.TotalFee = totalFee;
            return View(data);
        }

        public async Task<IActionResult> GenerateChallanList()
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
                    Paid = paid
                };
            }).ToList();

            ViewBag.TotalFee = totalFee;
            return View(data);
        }

        public async Task<IActionResult> PaymentUpdateList()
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
                    Paid = paid
                };
            }).ToList();

            ViewBag.TotalFee = totalFee;
            return View(data);
        }

        public async Task<IActionResult> GenerateChallan(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound();

            decimal totalFee = 150000;

            decimal paid = await _context.FeePayments
                .Where(f => f.StudentID == id)
                .SumAsync(f => (decimal?)f.AmountPaid) ?? 0;

            ViewBag.TotalFee = totalFee;
            ViewBag.Paid = paid;
            ViewBag.Due = totalFee - paid;
            ViewBag.IssueDate = DateTime.Now.ToString("dd-MMM-yyyy");
            ViewBag.DueDate = DateTime.Now.AddDays(10).ToString("dd-MMM-yyyy");

            return View(student);
        }

        public async Task<IActionResult> UpdatePayment(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound();

            decimal totalFee = 150000;

            decimal paid = await _context.FeePayments
                .Where(f => f.StudentID == id)
                .SumAsync(f => (decimal?)f.AmountPaid) ?? 0;

            ViewBag.TotalFee = totalFee;
            ViewBag.Paid = paid;
            ViewBag.Due = totalFee - paid;

            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> UpdatePayment(int studentId, decimal amountPaid, string paymentMethod)
        {
            try
            {
                var studentExists = await _context.Students
                    .AnyAsync(s => s.StudentID == studentId);

                if (!studentExists)
                {
                    TempData["Error"] = "Student not found. Please select student again.";
                    return RedirectToAction("PaymentUpdateList");
                }

                int feeId = await _context.FeeStructure
                    .Select(f => f.FeeID)
                    .FirstOrDefaultAsync();

                if (feeId == 0)
                {
                    TempData["Error"] = "Fee structure not found. Please add fee structure first.";
                    return RedirectToAction("PaymentUpdateList");
                }

                await _context.Database.ExecuteSqlRawAsync(
                    @"INSERT INTO FeePayments
              (StudentID, FeeID, AmountPaid, PaymentDate, PaymentMethod, TransactionID)
              VALUES
              ({0}, {1}, {2}, {3}, {4}, {5})",
                    studentId,
                    feeId,
                    amountPaid,
                    DateTime.Now,
                    paymentMethod,
                    "TXN-" + DateTime.Now.ToString("yyyyMMddHHmmss")
                );

                TempData["Success"] = "Payment updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Payment update failed: " + ex.Message;
            }

            return RedirectToAction("PaymentUpdateList");
        }

        public async Task<IActionResult> Reports()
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

            var records = students.Select(s =>
            {
                decimal paid = payments
                    .FirstOrDefault(p => p.StudentID == s.StudentID)?.Paid ?? 0;

                return new
                {
                    s.RollNo,
                    s.Name,
                    s.ProgramName,
                    TotalFee = totalFee,
                    Paid = paid,
                    Due = totalFee - paid,
                    Status = paid == 0 ? "Pending" : paid < totalFee ? "Partial" : "Paid"
                };
            }).ToList();

            ViewBag.TotalFeeAmount = records.Sum(r => r.TotalFee);
            ViewBag.TotalCollected = records.Sum(r => r.Paid);
            ViewBag.PendingDues = records.Sum(r => r.Due);

            return View(records);
        }
    }
}