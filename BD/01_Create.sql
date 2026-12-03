IF DB_ID(N'DSWI_T2_TITOURA') IS NULL CREATE DATABASE DSWI_T2_TITOURA;
GO
USE DSWI_T2_TITOURA;
GO
IF OBJECT_ID('dbo.Students','U') IS NULL CREATE TABLE dbo.Students(Id INT IDENTITY(1,1) PRIMARY KEY,Name NVARCHAR(100) NOT NULL,DateOfBirth DATE NOT NULL,Email NVARCHAR(100) NOT NULL UNIQUE);
IF OBJECT_ID('dbo.Courses','U') IS NULL CREATE TABLE dbo.Courses(Id INT IDENTITY(1,1) PRIMARY KEY,Name NVARCHAR(100) NOT NULL,Credit INT NOT NULL,Description NVARCHAR(255));
IF OBJECT_ID('dbo.StudentCourses','U') IS NULL CREATE TABLE dbo.StudentCourses(Id INT IDENTITY(1,1) PRIMARY KEY,StudentId INT NOT NULL,CourseId INT NOT NULL,FOREIGN KEY(StudentId) REFERENCES dbo.Students(Id) ON DELETE CASCADE,FOREIGN KEY(CourseId) REFERENCES dbo.Courses(Id) ON DELETE CASCADE);
IF NOT EXISTS(SELECT 1 FROM dbo.Courses) INSERT INTO dbo.Courses(Name,Credit,Description) VALUES(N'Matemáticas',5,N'Curso básico de matemáticas'),(N'Programación',4,N'Introducción a la programación en C#'),(N'Historia',3,N'Historia mundial moderna');
GO
