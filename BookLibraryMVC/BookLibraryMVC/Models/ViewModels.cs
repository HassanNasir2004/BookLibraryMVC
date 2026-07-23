using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace BookLibraryMVC.Models
{
    // ── Auth ────────────────────────────────────────────────
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class RegisterViewModel
    {
        [Required, StringLength(100), Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password), MinLength(6)]
        public string Password { get; set; }

        [Required, Compare("Password", ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password), Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }

        public string Role { get; set; }

        public RegisterViewModel()
        {
            Role = "Student";
        }
    }

    // ── Books ────────────────────────────────────────────────
    public class BookViewModel
    {
        public int    BookID     { get; set; }

        [Required, StringLength(200)]
        public string Title      { get; set; }

        [Required, StringLength(150)]
        public string Author     { get; set; }

        [Display(Name = "Cover Image")]
        public string CoverImage { get; set; }

        [Display(Name = "Upload Cover")]
        public HttpPostedFileBase CoverImageFile { get; set; }
    }

    // ── Borrow ───────────────────────────────────────────────
    public class BorrowHistoryViewModel
    {
        public int      RecordID   { get; set; }
        public string   BookTitle  { get; set; }
        public string   Author     { get; set; }
        public string   CoverImage { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned { get { return ReturnDate.HasValue; } }
    }

    // ── LINQ Query Results ───────────────────────────────────

    // Query 1
    public class BorrowDetailReport
    {
        public string   StudentName { get; set; }
        public string   BookTitle   { get; set; }
        public DateTime BorrowDate  { get; set; }
    }

    // Query 2
    public class BookBorrowCountReport
    {
        public string BookTitle         { get; set; }
        public int    TotalTimesBorrowed { get; set; }
    }

    // Query 3
    public class StudentNeverBorrowedReport
    {
        public string Name  { get; set; }
        public string Email { get; set; }
    }

    // Dashboard summary
    public class AdminDashboardViewModel
    {
        public int TotalBooks     { get; set; }
        public int TotalStudents  { get; set; }
        public int ActiveBorrows  { get; set; }
        public int ReturnedBooks  { get; set; }
        public List<BorrowDetailReport>        RecentBorrows  { get; set; }
        public List<BookBorrowCountReport>     TopBooks       { get; set; }
        public List<StudentNeverBorrowedReport> NeverBorrowed { get; set; }
    }
}
