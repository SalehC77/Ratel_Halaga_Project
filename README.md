📖 Alquds Student Management API

A professional Student & Halaqa Management API built with ASP.NET Core.
The system helps administrators, teachers, and students manage attendance, memorization progress, exams, leaderboards, and reporting.
It follows a Service + Controller architecture (single-layer service) ensuring clarity and maintainability.

✨ Features

👨‍🎓 Student Dashboard – Shows last memorized lesson, monthly progress, and leaderboard rank.

📊 Leaderboards – Rankings based on configurable criteria (attendance, memorization, review, exams).

🧑‍🏫 Teacher Reports – Consolidated statistics for student performance, attendance, and exam results.

📅 Exam Scheduling – Manager can define exam dates, preventing early access for teachers.

📑 Comprehensive Reporting – Summaries for students and halaqas (monthly/period-based).

🔐 Authentication & Authorization – Secure student/teacher/manager access using JWT.

🛠️ Tech Stack

Backend Framework: ASP.NET Core (C#)

Database: Microsoft SQL Server (Entity Framework Core ORM)

Authentication: JWT with role-based access (Manager, Teacher, Student)

Architecture: Controller + Service layer (no repository/unit of work overhead)

Logging & Monitoring: Microsoft ILogger + Structured Logs

📑 API Endpoints (Highlights)
🔐 Authentication

POST /auth/login → Login with email & password (returns JWT).

POST /auth/refresh → Renew JWT with refresh token.

👨‍🎓 Student

GET /students/{id}/dashboard → Get student dashboard (last lesson, leaderboard rank, monthly report).

GET /students/{id}/reports/monthly → Get monthly progress report.

🧑‍🏫 Teacher

GET /teachers/{id}/reports → Aggregate performance reports for their halaqa.

🏫 Halaqa

GET /halaqas/{id}/leaderboard?criteria=memorization&month=8 → Leaderboard by memorization for given month.

GET /halaqas/{id}/details → Full details (students, academic year, contact info).

📅 Exams

POST /exams → Manager creates new exam date (start/end).

GET /exams/validate-access/{teacherId} → Check teacher access availability before exam date.

🧮 Example Queries & Logic

Last Memorized Lesson (per student)

SELECT TOP 1 LessonId, LessonDate, Surah, AyahStart, AyahEnd
FROM MemorizationRecords
WHERE StudentId = @studentId
ORDER BY LessonDate DESC;


Leaderboard by Memorization (per Halaqa)

SELECT s.StudentId, s.FullName, COUNT(m.LessonId) AS TotalMemorized,
       RANK() OVER (ORDER BY COUNT(m.LessonId) DESC) AS Rank
FROM Students s
JOIN MemorizationRecords m ON s.StudentId = m.StudentId
WHERE s.HalaqaId = @halaqaId
GROUP BY s.StudentId, s.FullName;


Monthly Progress Report (per student)

SELECT COUNT(CASE WHEN Status = 'Present' THEN 1 END) AS TotalPresent,
       COUNT(CASE WHEN Status = 'Absent' THEN 1 END) AS TotalAbsent,
       COUNT(m.LessonId) AS TotalMemorized
FROM Attendance a
LEFT JOIN MemorizationRecords m ON a.StudentId = m.StudentId 
    AND MONTH(m.LessonDate) = @month
WHERE a.StudentId = @studentId AND MONTH(a.AttendanceDate) = @month;

🔐 Security Considerations

JWT Authentication with role-based claims.

Refresh tokens for session continuity.

Sensitive data (passwords, tokens) encrypted using ASP.NET Identity hashing.

Query access restricted per role (e.g., students cannot view other student dashboards).

📂 Folder Structure
src/
│
├── Controllers/         # API endpoints
├── Services/            # Business logic layer
├── DTOs/                # Data transfer objects
├── Models/              # EF Core entities
├── Mappings/            # AutoMapper profiles
└── Helpers/             # JWT, logging, utilities

✅ Pros & Cons
✅ Pros

Simple Service + Controller architecture → easy to maintain.

Scalable design with leaderboard filters (attendance, memorization, exams).

Secure JWT authentication with refresh token flow.

⚠️ Cons

No Repository/UnitOfWork abstraction (direct EF Core in services).

Requires careful query optimization for large datasets (leaderboards, reports).

Currently private project (no public installation guides).

🎯 Next Steps

 Add student mobile app integration (consume dashboard APIs).

 Implement teacher notification system (exam reminders, performance alerts).

 Enhance multi-criteria leaderboard customization per center.
