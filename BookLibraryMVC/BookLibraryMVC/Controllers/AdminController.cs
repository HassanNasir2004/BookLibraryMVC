using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BookLibraryMVC.Models;

namespace BookLibraryMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly BookLibraryContext db = new BookLibraryContext();

        // ── Auth Guard ───────────────────────────────────────
        private bool IsAdmin()
        {
            return Session["Role"] != null && Session["Role"].ToString() == "Admin";
        }

        private ActionResult GuardAdmin()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            return null;
        }

        // ── Dashboard ────────────────────────────────────────
        public ActionResult Dashboard()
        {
            var guard = GuardAdmin(); if (guard != null) return guard;

            // LINQ Query 1 – Student Name, Book Title, Borrow Date
            var recentBorrows = (from br in db.BorrowRecords
                                 join u  in db.Users  on br.UserID equals u.UserID
                                 join b  in db.Books  on br.BookID equals b.BookID
                                 orderby br.BorrowDate descending
                                 select new BorrowDetailReport
                                 {
                                     StudentName = u.Name,
                                     BookTitle   = b.Title,
                                     BorrowDate  = br.BorrowDate
                                 }).Take(10).ToList();

            // LINQ Query 2 – Book Title + Total Times Borrowed
            var topBooks = (from b  in db.Books
                            join br in db.BorrowRecords on b.BookID equals br.BookID into borrowGroup
                            from br in borrowGroup.DefaultIfEmpty()
                            group br by b.Title into g
                            orderby g.Count(x => x != null) descending
                            select new BookBorrowCountReport
                            {
                                BookTitle          = g.Key,
                                TotalTimesBorrowed = g.Count(x => x != null)
                            }).ToList();

            // LINQ Query 3 – Students who NEVER borrowed
            var borrowedIds = db.BorrowRecords.Select(br => br.UserID).Distinct();
            var neverBorrowed = (from u in db.Users
                                 where u.Role == "Student"
                                    && !borrowedIds.Contains(u.UserID)
                                 select new StudentNeverBorrowedReport
                                 {
                                     Name  = u.Name,
                                     Email = u.Email
                                 }).ToList();

            var vm = new AdminDashboardViewModel
            {
                TotalBooks    = db.Books.Count(),
                TotalStudents = db.Users.Count(u => u.Role == "Student"),
                ActiveBorrows = db.BorrowRecords.Count(br => br.ReturnDate == null),
                ReturnedBooks = db.BorrowRecords.Count(br => br.ReturnDate != null),
                RecentBorrows = recentBorrows,
                TopBooks      = topBooks,
                NeverBorrowed = neverBorrowed
            };

            return View(vm);
        }

        // ── Book List ─────────────────────────────────────────
        public ActionResult Books()
        {
            var guard = GuardAdmin(); if (guard != null) return guard;
            var books = db.Books.ToList();
            return View(books);
        }

        // ── Add Book ──────────────────────────────────────────
        [HttpGet]
        public ActionResult AddBook()
        {
            var guard = GuardAdmin(); if (guard != null) return guard;
            return View(new BookViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult AddBook(BookViewModel model)
        {
            var guard = GuardAdmin(); if (guard != null) return guard;

            if (ModelState.IsValid)
            {
                var book = new Book
                {
                    Title  = model.Title,
                    Author = model.Author,
                    CoverImage = SaveCoverImage(model.CoverImageFile)
                              ?? "/Content/images/default-cover.png"
                };
                db.Books.Add(book);
                db.SaveChanges();
                TempData["Success"] = "Book added successfully!";
                return RedirectToAction("Books");
            }
            return View(model);
        }

        // ── Edit Book ─────────────────────────────────────────
        [HttpGet]
        public ActionResult EditBook(int id)
        {
            var guard = GuardAdmin(); if (guard != null) return guard;
            var book = db.Books.Find(id);
            if (book == null) return HttpNotFound();

            var vm = new BookViewModel
            {
                BookID     = book.BookID,
                Title      = book.Title,
                Author     = book.Author,
                CoverImage = book.CoverImage
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult EditBook(BookViewModel model)
        {
            var guard = GuardAdmin(); if (guard != null) return guard;

            if (ModelState.IsValid)
            {
                var book = db.Books.Find(model.BookID);
                if (book == null) return HttpNotFound();

                book.Title  = model.Title;
                book.Author = model.Author;

                var newPath = SaveCoverImage(model.CoverImageFile);
                if (newPath != null) book.CoverImage = newPath;

                db.SaveChanges();
                TempData["Success"] = "Book updated successfully!";
                return RedirectToAction("Books");
            }
            return View(model);
        }

        // ── Delete Book ───────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DeleteBook(int id)
        {
            var guard = GuardAdmin(); if (guard != null) return guard;

            var book = db.Books.Find(id);
            if (book != null)
            {
                // remove borrow records first (FK constraint)
                var records = db.BorrowRecords.Where(br => br.BookID == id).ToList();
                db.BorrowRecords.RemoveRange(records);
                db.Books.Remove(book);
                db.SaveChanges();
                TempData["Success"] = "Book deleted.";
            }
            return RedirectToAction("Books");
        }

        // ── Reports ───────────────────────────────────────────
        // Reports (the 3 required LINQ JOIN queries) are rendered on the
        // Dashboard page, so this action simply redirects there.
        public ActionResult Reports()
        {
            var guard = GuardAdmin(); if (guard != null) return guard;
            return RedirectToAction("Dashboard");
        }

        // ── Helper: Save Uploaded Image ───────────────────────
        private string SaveCoverImage(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0) return null;

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var ext     = Path.GetExtension(file.FileName).ToLower();
            if (!Array.Exists(allowed, e => e == ext)) return null;

            var folder   = Server.MapPath("~/Content/images/");
            Directory.CreateDirectory(folder);
            var fileName = string.Format("cover_{0}{1}", Guid.NewGuid().ToString("N"), ext);
            file.SaveAs(Path.Combine(folder, fileName));
            return string.Format("/Content/images/{0}", fileName);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
