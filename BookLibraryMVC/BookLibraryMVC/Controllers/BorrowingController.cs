using System;
using System.Linq;
using System.Web.Mvc;
using BookLibraryMVC.Models;

namespace BookLibraryMVC.Controllers
{
    public class BorrowingController : Controller
    {
        private readonly BookLibraryContext db = new BookLibraryContext();

        // ── Auth Guard ───────────────────────────────────────
        private bool IsStudent()
        {
            return Session["UserID"] != null;
        }

        private ActionResult GuardStudent()
        {
            if (!IsStudent())
                return RedirectToAction("Login", "Account");
            return null;
        }

        private int CurrentUserID()
        {
            return (int)Session["UserID"];
        }

        // ── Browse Books ─────────────────────────────────────
        public ActionResult Index()
        {
            var guard = GuardStudent(); if (guard != null) return guard;

            var uid     = CurrentUserID();
            var books   = db.Books.ToList();
            var borrowed = db.BorrowRecords
                             .Where(br => br.UserID == uid && br.ReturnDate == null)
                             .Select(br => br.BookID)
                             .ToList();

            ViewBag.BorrowedBookIDs = borrowed;
            return View(books);
        }

        // ── Borrow a Book ─────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult BorrowBook(int bookId)
        {
            var guard = GuardStudent(); if (guard != null) return guard;

            var uid = CurrentUserID();

            // Prevent duplicate active borrow
            bool alreadyBorrowed = db.BorrowRecords.Any(br =>
                br.UserID == uid && br.BookID == bookId && br.ReturnDate == null);

            if (!alreadyBorrowed)
            {
                db.BorrowRecords.Add(new BorrowRecord
                {
                    UserID     = uid,
                    BookID     = bookId,
                    BorrowDate = DateTime.Today
                });
                db.SaveChanges();
                TempData["Success"] = "Book borrowed successfully!";
            }
            else
            {
                TempData["Error"] = "You have already borrowed this book.";
            }

            return RedirectToAction("Index");
        }

        // ── Return a Book ─────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult ReturnBook(int recordId)
        {
            var guard = GuardStudent(); if (guard != null) return guard;

            var record = db.BorrowRecords.Find(recordId);
            if (record != null && record.UserID == CurrentUserID() && record.ReturnDate == null)
            {
                record.ReturnDate = DateTime.Today;
                db.SaveChanges();
                TempData["Success"] = "Book returned successfully!";
            }

            return RedirectToAction("History");
        }

        // ── Borrow History ────────────────────────────────────
        public ActionResult History()
        {
            var guard = GuardStudent(); if (guard != null) return guard;

            var uid = CurrentUserID();

            // LINQ JOIN: BorrowRecords ⟶ Books  (filtered by current student)
            var history = (from br in db.BorrowRecords
                           join b  in db.Books on br.BookID equals b.BookID
                           where br.UserID == uid
                           orderby br.BorrowDate descending
                           select new BorrowHistoryViewModel
                           {
                               RecordID   = br.RecordID,
                               BookTitle  = b.Title,
                               Author     = b.Author,
                               CoverImage = b.CoverImage,
                               BorrowDate = br.BorrowDate,
                               ReturnDate = br.ReturnDate
                           }).ToList();

            return View(history);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
