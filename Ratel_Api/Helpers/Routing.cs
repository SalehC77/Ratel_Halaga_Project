using System.Data;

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
            public const string GetById = Prefix +"/{id:guid}";
            public const string Update = Prefix +"/{id:guid}";
            public const string Delete = Prefix +"/{id:guid}";
            public const string Details = Prefix+ "/details/{id:guid}";

        }
        public static class Center
        {
            public const string Prefix = Rule + "Center";

            public const string Add = Prefix;
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:guid}";
            public const string Update = Prefix + "/{id:guid}";
            public const string Delete = Prefix + "/{id:guid}";
            public const string Details = Prefix + "/details/{id:guid}";

        }
        public static class Home
        {
            public const string Prefix = Rule + "home";
            public const string summary = Prefix;


        }

        public static class Students
        {
            public const string Prefix = Rule + "students";

            public const string Add = Prefix;
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
            public const string ChangeHalaqa = Prefix + "/{id:int}/halagat/{halagaId:int}";
            public const string GetHalaqa = Prefix + "/{id:int}/halagat";
        }
        public static class Halaqas
        {
            public const string Prefix = Rule + "halaqas";

            public const string Add = Prefix;
            public const string GetAll =Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
            public const string Details = Prefix + "/details";
            public const string ChangeManhaj = Prefix + "/{id:int}/manhaj";
            public const string AssignTeacher = Prefix + "/{id:int}/teacher";
            public const string RemoveTeacher = Prefix + "/{id:int}/teacher";
            public const string AssignStudents = Prefix + "/{id:int}/students";
            public const string RemoveStudent = Prefix + "/{id:int}/students/{studentId:int}";
        }
        public static class Manhajs
        {
            public const string Prefix = Rule+"manhajs";
            public const string Add = Prefix;
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
            public const string Details = Prefix + "/details";
            public const string Exists = Prefix + "/exists";
        }
        public static class MemorizationPaths
        {
            public const string Prefix = Rule+"memorization-paths";
            public const string Add =Prefix;
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix+ "/{id:int}";
            public const string Details = Prefix+"details";
            public const string Exists = Prefix + "/exists";
        }



        public static class Exams

        { 
            public const string Prefix = Rule + "exams";

            public const string Prepare = Prefix ;
            public const string Save = Prefix;

            public const string Add = Prefix;
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
           
        }
        public static class ExamsTypes
        {
            public const string Prefix = Rule + "examstypes";

            public const string Add = Prefix;
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
           
        }
        public static class Auth
        {
            public const string Prefix = Rule + "auth";

            public const string Login = Prefix + "/login";
            public const string Register = Prefix + "/register";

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
            public const string Add = Prefix;
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }
        public static class Activities
        {
            public const string Prefix = Rule + "activities";
            public const string Add = Prefix;
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }
        
        public static class NotificationSchedules
        {
            public const string Prefix = Rule + "notification-schedules";
            public const string Add = Prefix;
            public const string GetCurrent = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }

        public static class DailyMemorizationRouting
        {
            public const string Prefix = Rule + "memorization";
            public const string Add = Prefix;
            public const string Get = Prefix;
            public const string GetLast = Prefix +"/last{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }

        public static class DailyReviewRouting
        {
            public const string Prefix = Rule + "Review";
            public const string Add = Prefix;
            public const string Get = Prefix;
            public const string GetLast = Prefix + "/last{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }


        public static class StudentAttendanceRouting
        {
            public const string Prefix = Rule + "student-attendance";

            public const string Add = Prefix+"Add"  ;
            public const string UpdateList = Prefix +"Update";

            public const string HalaqaStatistics = Prefix + "/halaqa/{halaqaId:int}/statistics";
            public const string OverallStatistics = Prefix + "/overall-statistics";

  
            public const string HalaqaStudentsPercentage = Prefix + "/halaqa/{halaqaId:int}/students/attendance-percentage";
            public const string StudentPercentage = Prefix + "/students/{studentId:int}/attendance-percentage";

 
            public const string HalaqaAttendanceRecord = Prefix + "/halaqa/{halaqaId:int}/attendance";
            public const string HalaqaAttendanceEdit = Prefix + "/halaqa/{halaqaId:int}/attendance/edit-record";

            public const string TopStudents = Prefix + "/halaqa/{halaqaId:int}/statistics/top-students";
        }



        public static class TeacherAttendance
        {
            public const string Prefix = Rule + "teacher-attendance";

            // POST: api/teacher-attendance
            public const string Add = Prefix+"Add";

            // PUT: api/teacher-attendance/{id:int}
            public const string Update = Prefix + "/{id:int}/Update";

            // GET: api/teacher-attendance/daily
            public const string GetDaily = Prefix + "/daily";

            // GET: api/teacher-attendance/percentage/{teacherId:int}
            public const string GetPercentage = Prefix + "/percentage/{teacherId:int}";

            // GET: api/teacher-attendance/statistics
            public const string GetStatistics = Prefix + "/statistics";

            // GET: api/teacher-attendance/logs/{teacherId:int}
            public const string GetLogs = Prefix + "/logs/{teacherId:int}";
        }


    }
}
