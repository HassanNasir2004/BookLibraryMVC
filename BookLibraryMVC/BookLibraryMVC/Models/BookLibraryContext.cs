using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookLibraryMVC.Models
{
    // -------------------------------------------------------
    // Entity Classes  (DB First – matches the SQL schema)
    // -------------------------------------------------------

    [Table("Users")]
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required, StringLength(100), Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required, StringLength(150), EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(256)]
        public string Password { get; set; }

        [Required, StringLength(20)]
        public string Role { get; set; }   // "Admin" | "Student"

        // Navigation
        public virtual ICollection<BorrowRecord> BorrowRecords { get; set; }
    }

    [Table("Books")]
    public class Book
    {
        [Key]
        public int BookID { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        [Required, StringLength(150)]
        public string Author { get; set; }

        [StringLength(300), Display(Name = "Cover Image")]
        public string CoverImage { get; set; }

        // Navigation
        public virtual ICollection<BorrowRecord> BorrowRecords { get; set; }
    }

    [Table("BorrowRecords")]
    public class BorrowRecord
    {
        [Key]
        public int RecordID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public int BookID { get; set; }

        [Required, DataType(DataType.Date), Display(Name = "Borrow Date")]
        public DateTime BorrowDate { get; set; }

        [DataType(DataType.Date), Display(Name = "Return Date")]
        public DateTime? ReturnDate { get; set; }

        // Navigation
        [ForeignKey("UserID")]
        public virtual User User { get; set; }

        [ForeignKey("BookID")]
        public virtual Book Book { get; set; }
    }

    // -------------------------------------------------------
    // DbContext
    // -------------------------------------------------------
    public class BookLibraryContext : DbContext
    {
        public BookLibraryContext() : base("name=BookLibraryDB") { }

        public DbSet<User>         Users         { get; set; }
        public DbSet<Book>         Books         { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
