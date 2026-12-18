-- Optional: run in phpMyAdmin. The app also creates this automatically.
CREATE DATABASE IF NOT EXISTS student_info_db;
USE student_info_db;
CREATE TABLE IF NOT EXISTS Students (
    StudentID VARCHAR(50)  NOT NULL PRIMARY KEY,
    FullName  VARCHAR(150) NOT NULL,
    Course    VARCHAR(100) NOT NULL,
    YearLevel VARCHAR(10),
    Email     VARCHAR(150)
);
