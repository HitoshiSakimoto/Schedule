using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class SQL
    {
        //    CREATE TABLE Schedule(
        //    Id INT PRIMARY KEY IDENTITY(1,1),
        //    TeacherName NVARCHAR(100) NOT NULL,
        //    SubjectName NVARCHAR(100) NOT NULL,
        //    DayOfWeek NVARCHAR(20) NOT NULL,
        //    Lesson1 BIT DEFAULT 0,
        //    Lesson2 BIT DEFAULT 0,
        //    Lesson3 BIT DEFAULT 0,
        //    Lesson4 BIT DEFAULT 0,
        //    Lesson5 BIT DEFAULT 0,
        //    Lesson6 BIT DEFAULT 0
        //);

        //INSERT INTO Schedule(TeacherName, SubjectName, DayOfWeek, Lesson1, Lesson2, Lesson3, Lesson4, Lesson5, Lesson6)
        //VALUES
        //('Аслан А.', 'Информатика', 'ПНД', 0, 0, 0, 0, 0, 0),
        //('Павел Л.', 'Математика', 'ПНД', 0, 0, 0, 0, 0, 0),
        //('Влад И.', 'Физика', 'ПНД', 0, 0, 0, 0, 0, 0);

        //        -- Убедитесь, что имена колонок совпадают с кодом выше
        //CREATE TABLE Schedule(
        //    Id INT PRIMARY KEY IDENTITY(1,1),
        //    TeacherName NVARCHAR(100),
        //    SubjectName NVARCHAR(100),
        //    DayOfWeek NVARCHAR(20),
        //    Lesson1 BIT, -- Соответствует @p1
        //    Lesson2 BIT, -- Соответствует @p2
        //    Lesson3 BIT, -- Соответствует @p3
        //    Lesson4 BIT, -- Соответствует @p4
        //    Lesson5 BIT, -- Соответствует @p5
        //    Lesson6 BIT  --Соответствует @p6
        //);
    }
}
