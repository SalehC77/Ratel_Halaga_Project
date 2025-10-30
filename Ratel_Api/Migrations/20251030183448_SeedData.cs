using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed AcademicYear (500 records)
            var academicYears = new object[500, 6];
            for (int i = 1; i <= 500; i++)
            {
                academicYears[i - 1, 0] = i;
                academicYears[i - 1, 1] = $"Academic Year {i}";
                academicYears[i - 1, 2] = new DateOnly(2020 + (i % 10), 9, 1);
                academicYears[i - 1, 3] = new DateOnly(2021 + (i % 10), 6, 30);
                academicYears[i - 1, 4] = i % 2 == 1;
                academicYears[i - 1, 5] = new DateOnly(2021 + (i % 10), 5, 31);
            }
            migrationBuilder.InsertData(
                table: "AcademicYear",
                columns: new[] { "AcademicYearID", "AcademicYear", "DateOfBeginYear", "DateOfEndYear", "IsActive", "StudentRegistrationSuspensionDate" },
                values: academicYears);

            // Seed Person (500 records)
            var persons = new object[500, 6];
            for (int i = 1; i <= 500; i++)
            {
                persons[i - 1, 0] = i;
                persons[i - 1, 1] = $"Person Name {i}";
                persons[i - 1, 2] = $"+96312345{i:D4}";
                persons[i - 1, 3] = $"Address {i}";
                persons[i - 1, 4] = new DateTime(1980 + (i % 40), (i % 12) + 1, (i % 28) + 1);
                persons[i - 1, 5] = 0; // EmployeeId set to 0 initially
            }
            migrationBuilder.InsertData(
                table: "People",
                columns: new[] { "PersonId", "FullName", "PhoneNumber", "Address", "BirthDate", "EmployeeId" },
                values: persons);

            // Seed Parent (500 records)
            var parents = new object[500, 4];
            for (int i = 1; i <= 500; i++)
            {
                parents[i - 1, 0] = i;
                parents[i - 1, 1] = $"Parent Name {i}";
                parents[i - 1, 2] = $"+96312345{i:D4}";
                parents[i - 1, 3] = $"+96312345{i:D4}";
            }
            migrationBuilder.InsertData(
                table: "Parents",
                columns: new[] { "ParentID", "Name", "WhatsUpNumber", "PhoneNumber" },
                values: parents);

            // Seed ExamType (500 records)
            var examTypes = new object[500, 3];
            for (int i = 1; i <= 500; i++)
            {
                examTypes[i - 1, 0] = i;
                examTypes[i - 1, 1] = $"Exam Type {i}";
                examTypes[i - 1, 2] = 100m;
            }
            migrationBuilder.InsertData(
                table: "ExamType",
                columns: new[] { "Id", "Name", "Degree" },
                values: examTypes);

            // Seed MistakeType (500 records)
            var mistakeTypes = new object[500, 3];
            for (int i = 1; i <= 500; i++)
            {
                mistakeTypes[i - 1, 0] = i;
                mistakeTypes[i - 1, 1] = $"Mistake Type {i}";
                mistakeTypes[i - 1, 2] = 5m;
            }
            migrationBuilder.InsertData(
                table: "MistakeType",
                columns: new[] { "Id", "Name", "Degree" },
                values: mistakeTypes);

            // Seed Manhaj (500 records)
            var manhajs = new object[500, 8];
            for (int i = 1; i <= 500; i++)
            {
                manhajs[i - 1, 0] = i;
                manhajs[i - 1, 1] = $"Manhaj {i}";
                manhajs[i - 1, 2] = $"picture{i}.jpg";
                manhajs[i - 1, 3] = $"Author {i}";
                manhajs[i - 1, 4] = 30;
                manhajs[i - 1, 5] = $"path/to/pdf{i}.pdf";
                manhajs[i - 1, 6] = $"Target Audience {i}";
                manhajs[i - 1, 7] = $"Goals {i}";
            }
            migrationBuilder.InsertData(
                table: "Manhaj",
                columns: new[] { "ManhajID", "Name", "Picture", "AuthorName", "NumberOfLessons", "PdfFilePath", "TargetAudionce", "Goals" },
                values: manhajs);

            // Seed MemorizationPath (500 records)
            var memorizationPaths = new object[500, 4];
            for (int i = 1; i <= 500; i++)
            {
                memorizationPaths[i - 1, 0] = i;
                memorizationPaths[i - 1, 1] = $"Surah {i}";
                memorizationPaths[i - 1, 2] = $"Surah {i + 1}";
                memorizationPaths[i - 1, 3] = $"Path {i}";
            }
            migrationBuilder.InsertData(
                table: "MemorizationPath",
                columns: new[] { "PathID", "MemorizeFrom", "MemorizeTo", "Name" },
                values: memorizationPaths);

            // Seed Employee (500 records)
            var employees = new object[500, 12];
            for (int i = 1; i <= 500; i++)
            {
                employees[i - 1, 0] = i;
                employees[i - 1, 1] = $"Job Title {i}";
                employees[i - 1, 2] = $"Education {i}";
                employees[i - 1, 3] = $"Experience {i}";
                employees[i - 1, 4] = $"Courses {i}";
                employees[i - 1, 5] = $"{i:D10}";
                employees[i - 1, 6] = i % 2 == 0 ? "Married" : "Single";
                employees[i - 1, 7] = $"Level {i}";
                employees[i - 1, 8] = $"PP{i:D7}";
                employees[i - 1, 9] = i % 2 == 0;
                employees[i - 1, 10] = i;
                employees[i - 1, 11] = $"user{i}";
            }
            migrationBuilder.InsertData(
                table: "Employee",
                columns: new[] { "EmployeeId", "JobTitle", "Education", "Experience", "Courses", "NationalId", "MaritalStatus", "MemorizationLevel", "PassportNumber", "IsMojaz", "PersonId", "UserName" },
                values: employees);

            // Seed Teacher (500 records)
            var teachers = new object[500, 4];
            for (int i = 1; i <= 500; i++)
            {
                teachers[i - 1, 0] = i;
                teachers[i - 1, 1] = $"Level {i % 30}";
                teachers[i - 1, 2] = i;
                teachers[i - 1, 3] = i;
            }
            migrationBuilder.InsertData(
                table: "Teacher",
                columns: new[] { "TeacherID", "AmountOfMemorization", "PersonID", "EmployeeID" },
                values: teachers);

            // Seed Halaqa (500 records)
            var halaqas = new object[500, 6];
            for (int i = 1; i <= 500; i++)
            {
                halaqas[i - 1, 0] = i;
                halaqas[i - 1, 1] = $"Halaqa {i}";
                halaqas[i - 1, 2] = i % 2 == 0 ? "Morning" : "Evening";
                halaqas[i - 1, 3] = ((i - 1) % 500) + 1;
                halaqas[i - 1, 4] = ((i - 1) % 500) + 1;
                halaqas[i - 1, 5] = 30;
            }
            migrationBuilder.InsertData(
                table: "Halaqa",
                columns: new[] { "HalaqaID", "Name", "Period", "TeacherID", "AcademicYearID", "Capacity" },
                values: halaqas);

            // Seed Student (500 records)
            var students = new object[500, 10];
            for (int i = 1; i <= 500; i++)
            {
                students[i - 1, 0] = i;
                students[i - 1, 1] = $"Level {i}";
                students[i - 1, 2] = $"Qualification {i}";
                students[i - 1, 3] = ((i - 1) % 500) + 1;
                students[i - 1, 4] = ((i - 1) % 500) + 1;
                students[i - 1, 5] = $"Surah {i}";
                students[i - 1, 6] = $"Juz {i % 30}";
                students[i - 1, 7] = i % 30;
                students[i - 1, 8] = i;
                students[i - 1, 9] = DateTime.Now;
            }
            migrationBuilder.InsertData(
                table: "Student",
                columns: new[] { "StudentID", "CurrentEducationalLevel", "EducationalQualification", "HalaqaID", "ParentID", "BeginOfMemorize", "MemorizationQuorum", "CurrentMemorizedJuz", "PersonId", "CreatedAt" },
                values: students);

            // Seed HalaqaManhaj (500 records)
            var halaqaManhajs = new object[500, 3];
            for (int i = 1; i <= 500; i++)
            {
                halaqaManhajs[i - 1, 0] = i;
                halaqaManhajs[i - 1, 1] = ((i - 1) % 500) + 1;
                halaqaManhajs[i - 1, 2] = ((i - 1) % 500) + 1;
            }
            migrationBuilder.InsertData(
                table: "HalaqaManhaj",
                columns: new[] { "HalaqaManhajID", "HalaqaID", "ManhajID" },
                values: halaqaManhajs);

            // Seed PathHalaqaRelationship (500 records)
            var pathHalaqaRelationships = new object[500, 4];
            for (int i = 1; i <= 500; i++)
            {
                pathHalaqaRelationships[i - 1, 0] = i;
                pathHalaqaRelationships[i - 1, 1] = ((i - 1) % 500) + 1;
                pathHalaqaRelationships[i - 1, 2] = ((i - 1) % 500) + 1;
                pathHalaqaRelationships[i - 1, 3] = ((i - 1) % 500) + 1;
            }
            migrationBuilder.InsertData(
                table: "Path_Halaqa_Relationship",
                columns: new[] { "PathHalaqaID", "PathID", "HalaqaID", "MemorizationPathPathId" },
                values: pathHalaqaRelationships);

            // Seed TeacherAttendance (500 records)
            var teacherAttendances = new object[500, 4];
            for (int i = 1; i <= 500; i++)
            {
                teacherAttendances[i - 1, 0] = i;
                teacherAttendances[i - 1, 1] = ((i - 1) % 500) + 1;
                teacherAttendances[i - 1, 2] = new DateOnly(2024, (i % 12) + 1, (i % 28) + 1);
                teacherAttendances[i - 1, 3] = (i % 3) + 1;
            }
            migrationBuilder.InsertData(
                table: "TeacherAttendance",
                columns: new[] { "TeacherAttendanceID", "TeacherID", "Date", "Status" },
                values: teacherAttendances);

            // Seed StudentAttendance (500 records)
            var studentAttendances = new object[500, 5];
            for (int i = 1; i <= 500; i++)
            {
                studentAttendances[i - 1, 0] = i;
                studentAttendances[i - 1, 1] = ((i - 1) % 500) + 1;
                studentAttendances[i - 1, 2] = ((i - 1) % 500) + 1;
                studentAttendances[i - 1, 3] = new DateOnly(2024, (i % 12) + 1, (i % 28) + 1);
                studentAttendances[i - 1, 4] = (i % 3) + 1; // AttendanceStatus: 1=Absent, 2=Present, 3=Late
            }
            migrationBuilder.InsertData(
                table: "StudentAttendance",
                columns: new[] { "StudentAttendanceId", "StudentId", "HalaqaId", "date", "AttendanceStatus" },
                values: studentAttendances);

            // Seed DailyMemorization (500 records)
            var dailyMemorizations = new object[500, 8];
            for (int i = 1; i <= 500; i++)
            {
                dailyMemorizations[i - 1, 0] = i;
                dailyMemorizations[i - 1, 1] = ((i - 1) % 500) + 1;
                dailyMemorizations[i - 1, 2] = new DateTime(2024, (i % 12) + 1, (i % 28) + 1);
                dailyMemorizations[i - 1, 3] = $"Surah {i}";
                dailyMemorizations[i - 1, 4] = (i % 600) + 1;
                dailyMemorizations[i - 1, 5] = ((i % 600) + 1) + 1;
                dailyMemorizations[i - 1, 6] = 80 + (i % 20);
                dailyMemorizations[i - 1, 7] = $"Appreciation {i}";
            }
            migrationBuilder.InsertData(
                table: "DailyMemorization",
                columns: new[] { "Id", "StudentID", "Date", "Surah", "FromPage", "ToPage", "StudentGrade", "Appreciation" },
                values: dailyMemorizations);

            // Seed DailyReview (500 records)
            var dailyReviews = new object[500, 8];
            for (int i = 1; i <= 500; i++)
            {
                dailyReviews[i - 1, 0] = i;
                dailyReviews[i - 1, 1] = ((i - 1) % 500) + 1;
                dailyReviews[i - 1, 2] = new DateOnly(2024, (i % 12) + 1, (i % 28) + 1);
                dailyReviews[i - 1, 3] = $"Surah {i}";
                dailyReviews[i - 1, 4] = (i % 286) + 1;
                dailyReviews[i - 1, 5] = ((i % 286) + 1) + 10;
                dailyReviews[i - 1, 6] = 80 + (i % 20);
                dailyReviews[i - 1, 7] = $"Appreciation {i}";
            }
            migrationBuilder.InsertData(
                table: "DailyReview",
                columns: new[] { "Id", "StudentID", "Date", "Surah", "FromNumber", "ToNumber", "StudentGrade", "Appreciation" },
                values: dailyReviews);

            // Seed Exam (500 records)
            var exams = new object[500, 11];
            for (int i = 1; i <= 500; i++)
            {
                exams[i - 1, 0] = i;
                exams[i - 1, 1] = ((i - 1) % 500) + 1;
                exams[i - 1, 2] = ((i - 1) % 500) + 1;
                exams[i - 1, 3] = new DateTime(2024, (i % 12) + 1, (i % 28) + 1, 9, 0, 0);
                exams[i - 1, 4] = new DateTime(2024, (i % 12) + 1, (i % 28) + 1, 11, 0, 0);
                exams[i - 1, 5] = "user1";
                exams[i - 1, 6] = $"Notes {i}";
                exams[i - 1, 7] = DateTime.Now;
                exams[i - 1, 8] = ((i - 1) % 500) + 1;
                exams[i - 1, 9] = 80m + (i % 20);
                exams[i - 1, 10] = $"Appreciation {i}";
            }
            migrationBuilder.InsertData(
                table: "Exam",
                columns: new[] { "Id", "StudentID", "ManhajID", "StartDateTime", "EndDateTime", "UserId", "Notes", "CreatedAt", "ExamTypeId", "StudentGrade", "StudentAppreciation" },
                values: exams);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Delete in reverse order to respect foreign key constraints

            // Delete Exam (third-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "Exam",
                    keyColumn: "Id",
                    keyValue: i);
            }

            // Delete DailyReview (third-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "DailyReview",
                    keyColumn: "Id",
                    keyValue: i);
            }

            // Delete DailyMemorization (third-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "DailyMemorization",
                    keyColumn: "Id",
                    keyValue: i);
            }

            // Delete StudentAttendance (third-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "StudentAttendance",
                    keyColumn: "StudentAttendanceId",
                    keyValue: i);
            }

            // Delete TeacherAttendance (second-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "TeacherAttendance",
                    keyColumn: "TeacherAttendanceID",
                    keyValue: i);
            }

            // Delete PathHalaqaRelationship (second-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "Path_Halaqa_Relationship",
                    keyColumn: "PathHalaqaID",
                    keyValue: i);
            }

            // Delete HalaqaManhaj (second-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "HalaqaManhaj",
                    keyColumn: "HalaqaManhajID",
                    keyValue: i);
            }

            // Delete Student (second-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "Student",
                    keyColumn: "StudentID",
                    keyValue: i);
            }

            // Delete Halaqa (first-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "Halaqa",
                    keyColumn: "HalaqaID",
                    keyValue: i);
            }

            // Delete Teacher (first-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "Teacher",
                    keyColumn: "TeacherID",
                    keyValue: i);
            }

            // Delete Employee (first-level dependent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "Employee",
                    keyColumn: "EmployeeId",
                    keyValue: i);
            }

            // Delete MemorizationPath (independent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "MemorizationPath",
                    keyColumn: "PathID",
                    keyValue: i);
            }

            // Delete Manhaj (independent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "Manhaj",
                    keyColumn: "ManhajID",
                    keyValue: i);
            }

            // Delete MistakeType (independent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "MistakeType",
                    keyColumn: "Id",
                    keyValue: i);
            }

            // Delete ExamType (independent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "ExamType",
                    keyColumn: "Id",
                    keyValue: i);
            }

            // Delete Parent (independent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "Parents",
                    keyColumn: "ParentID",
                    keyValue: i);
            }

            // Delete Person (independent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "People",
                    keyColumn: "PersonId",
                    keyValue: i);
            }

            // Delete AcademicYear (independent)
            for (int i = 1; i <= 500; i++)
            {
                migrationBuilder.DeleteData(
                    table: "AcademicYear",
                    keyColumn: "AcademicYearID",
                    keyValue: i);
            }
        }
    }
}
