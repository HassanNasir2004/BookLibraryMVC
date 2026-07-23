-- BookLibrary Database Script

CREATE DATABASE BookLibraryDB;
GO

USE BookLibraryDB;
GO

-- Users Table
CREATE TABLE Users (
    UserID      INT IDENTITY(1,1) PRIMARY KEY,
    Name        NVARCHAR(100)  NOT NULL,
    Email       NVARCHAR(150)  NOT NULL UNIQUE,
    Password    NVARCHAR(256)  NOT NULL,  -- stored as SHA-256 hash
    Role        NVARCHAR(20)   NOT NULL   -- 'Admin' or 'Student'
);
GO

-- Books Table
CREATE TABLE Books (
    BookID      INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(200)  NOT NULL,
    Author      NVARCHAR(150)  NOT NULL,
    CoverImage  NVARCHAR(300)  NULL       -- relative path e.g. /Content/images/cover_1.jpg
);
GO

-- BorrowRecords Table
CREATE TABLE BorrowRecords (
    RecordID    INT IDENTITY(1,1) PRIMARY KEY,
    UserID      INT            NOT NULL REFERENCES Users(UserID),
    BookID      INT            NOT NULL REFERENCES Books(BookID),
    BorrowDate  DATE           NOT NULL DEFAULT GETDATE(),
    ReturnDate  DATE           NULL      -- NULL means not yet returned
);
GO

-- =============================================
-- Seed Data
-- =============================================

-- Passwords are SHA-256 (hex, lowercase, no dashes) of "Admin@123" and "Student@123"
INSERT INTO Users (Name, Email, Password, Role) VALUES
('Muhammad Ahmed',  'admin@library.com',   'e86f78a8a3caf0b60d8e74e5942aa6d86dc150cd3c03338aef25b7d2d7e3acc7', 'Admin'),
('Ayesha Khan',      'ayesha@student.com', 'b2a1f4fd0a460606b34c8913e2981dac8d2e283d778aba586c416ee2629bfa54', 'Student'),
('Bilal Hussain',    'bilal@student.com',  'b2a1f4fd0a460606b34c8913e2981dac8d2e283d778aba586c416ee2629bfa54', 'Student'),
('Fatima Malik',     'fatima@student.com', 'b2a1f4fd0a460606b34c8913e2981dac8d2e283d778aba586c416ee2629bfa54', 'Student'),
('Usman Tariq',      'usman@student.com',  'b2a1f4fd0a460606b34c8913e2981dac8d2e283d778aba586c416ee2629bfa54', 'Student');
GO

INSERT INTO Books (Title, Author, CoverImage) VALUES
('Clean Code',                    'Robert C. Martin',  '/Content/images/default-cover.png'),
('The Pragmatic Programmer',      'David Thomas',      '/Content/images/default-cover.png'),
('Design Patterns',               'Gang of Four',      '/Content/images/default-cover.png'),
('Introduction to Algorithms',    'CLRS',              '/Content/images/default-cover.png'),
('You Don''t Know JS',            'Kyle Simpson',      '/Content/images/default-cover.png');
GO

INSERT INTO BorrowRecords (UserID, BookID, BorrowDate, ReturnDate) VALUES
(2, 1, '2024-01-10', '2024-01-24'),
(2, 2, '2024-02-01', NULL),
(3, 1, '2024-01-15', '2024-01-29'),
(3, 3, '2024-03-01', NULL);
GO

-- =============================================
-- LINQ Equivalent Views (for reference)
-- =============================================

-- Query 1: Student Name, Book Title, Borrow Date
CREATE VIEW vw_BorrowDetails AS
SELECT u.Name  AS StudentName,
       b.Title AS BookTitle,
       br.BorrowDate
FROM   BorrowRecords br
JOIN   Users u ON br.UserID = u.UserID
JOIN   Books b ON br.BookID = b.BookID;
GO

-- Query 2: Book Title, Total Times Borrowed
CREATE VIEW vw_BookBorrowCount AS
SELECT b.Title, COUNT(br.RecordID) AS TotalTimesBorrowed
FROM   Books b
LEFT JOIN BorrowRecords br ON b.BookID = br.BookID
GROUP BY b.BookID, b.Title;
GO

-- Query 3: Students who never borrowed any book
CREATE VIEW vw_StudentsNeverBorrowed AS
SELECT u.UserID, u.Name, u.Email
FROM   Users u
WHERE  u.Role = 'Student'
  AND  u.UserID NOT IN (SELECT DISTINCT UserID FROM BorrowRecords);
GO
