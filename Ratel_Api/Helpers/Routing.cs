
namespace Ratel_Api.Helpers
{
    public static class Routing
    {
        public const string Root = "api";
        public const string Rule = Root + "/";
        public static class Users
        {
            public const string Prefix = Rule + "users";

            public const string Add = Prefix;
            public const string GetAll = Prefix ;
            public const string GetById = Prefix +"/{id:int}";
            public const string Update = Prefix +"/{id:int}";
            public const string Delete = Prefix +"/{id:int}";
            public const string Details = Prefix+ "/details/{id:int}";

        }
        public static class Center
        {
            public const string Prefix = Rule + "Center";

            public const string Add = Prefix;
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
            public const string Details = Prefix + "/details/{id:int}";

        }
        public static class Home
        {
            public const string Prefix = Rule + "home";
            public const string summary = Prefix;


        }

        public static class Students
        {
            public const string Prefix = Rule + "students";
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Details = Prefix + "/details/{id:int}";

            public const string Add = Prefix;

            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }
        public static class Halaqas
        {
            public const string Prefix = Rule + "halaqas";


            public const string GetAll =Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Details = Prefix + "/details/{id:int}";
            public const string Add = Prefix;
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";


        }
  
        public static class Manhajs
        {
            public const string Prefix = Rule+"manhajs";

            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Details = Prefix + "/details/{id:int}";

            public const string Add = Prefix;
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }
        public static class MemorizationPaths
        {
            public const string Prefix = Rule+"memorization-paths";
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Details = Prefix + "details/{id:int}";
            public const string Add =Prefix;
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix+ "/{id:int}";
        }




        public static class Auth
        {
            public const string Prefix = Rule + "auth";

            public const string Login = Prefix + "/login";
            public const string Register = Prefix + "/register";
            public const string Me = Prefix + "/me";

            public static class PasswordReset
            {
                public const string Prefix = Auth.Prefix + "/password-reset";

                public const string SendCode = Prefix + "/send-code";
                public const string VerifyCode = Prefix + "/verify-code";
                public const string Confirm = Prefix + "/confirm";
            }


            public const string ConfirmEmailOtp = Prefix + "/confirm-email-otp";
        }
        public static class MistakeTypes
        {
            public const string Prefix = Rule + "mistake-types";
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Add = Prefix;

            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }
        public static class Activities
        {
            public const string Prefix = Rule + "activities";
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Add = Prefix;

            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }
        
        public static class NotificationSchedules
        {
            public const string Prefix = Rule + "notification-schedules";
            public const string GetCurrent = Prefix;
            public const string Add = Prefix;

            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }

        public static class DailyMemorization
        {
            public const string Prefix = Rule + "daily-memorization";
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Add = Prefix;
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }

        public static class DailyReviews
        {
            public const string Prefix = Rule + "Review";
            public const string GetAll = Prefix;
            public const string Add = Prefix;

            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
            public const string GetById = Prefix + "{id:int}";

        }


        public static class StudentAttendances
        {
            public const string Prefix = Rule + "student-attendance";

            public const string Add = Prefix ;
            public const string UpdateList = Prefix +"{Id:int}";

            public const string HalaqaStatistics = Prefix + "/halaqa/{halaqaId:int}/statistics";
            public const string OverallStatistics = Prefix + "/overall-statistics";

  
            public const string HalaqaStudentsPercentage = Prefix + "/halaqa/{halaqaId:int}/students/attendance-percentage";
            public const string StudentPercentage = Prefix + "/students/{studentId:int}/attendance-percentage";

 
            public const string HalaqaAttendanceRecord = Prefix + "/halaqa/{halaqaId:int}/attendance";
            public const string HalaqaAttendanceEdit = Prefix + "/halaqa/{halaqaId:int}/attendance/edit-record";

            public const string TopStudents = Prefix + "/halaqa/{halaqaId:int}/statistics/top-students";
        }



        public static class TeacherAttendances
        {
            public const string Prefix = Rule + "teacher-attendance";

            public const string Add = Prefix+"/Add";

            public const string Update = Prefix + "/{id:int}/Update";

            public const string GetDaily = Prefix + "/daily";

            public const string GetPercentage = Prefix + "/percentage/{teacherId:int}";

            public const string GetStatistics = Prefix + "/statistics";

            public const string GetLogs = Prefix + "/logs/{teacherId:int}";
        }

        public static class AppreciationGrades
        {
            public const string Prefix = Rule + "appreciation-grades";

            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Add = Prefix;
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }
        public static class DailyRecords
        {
            public const string Prefix = Rule + "daily-records";

            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Add = Prefix;
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }
        public static class Exams
        {
            public const string Prefix = Rule + "exams";

            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Add = Prefix;
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }

        public static class ExamResults
        {
            public const string Prefix = Rule + "exam-results";

            public const string SaveMemorization = Prefix + "/memorization";
            public const string SaveManhaj = Prefix + "/manhaj";
            public const string GetStudentExam = Prefix + "/{examId:int}/students/{studentId:int}";
            public const string GetTeacherExams = Prefix + "/teacher/{teacherUserId:int}";
        }

    }
}
