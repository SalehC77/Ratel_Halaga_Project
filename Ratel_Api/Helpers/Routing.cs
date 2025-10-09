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
        public static class Students
        {
            public const string Prefix = Rule + "students";

            public const string Add = Prefix;
            public const string GetAll = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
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

        public static class Attendance
        {
            public const string Prefix = Rule + "attendance";

            public const string AddStudentEval = Prefix+"/student";
            public const string UpdateStudentEval = Prefix + "/{id:int}"+"student";
            public const string GetStudentEval = Prefix + "/{id:int}"+"student";
            public const string GetStudentsDaily = Prefix + "/{halaqaId:int}"+"student";

            public const string AddTeacherAttendance = Prefix+"/teacher" ;
            public const string UpdateTeacherAttendance = Prefix +"{id:int}"+"teacher";
            public const string GetTeacherDaily = Prefix +"teacher";
        }

        public static class Exams
        {
            public const string Prefix = Rule + "exams";

            public const string Prepare = Prefix ;
            public const string Save = Prefix;
        }
        public static class Center
        {
            public const string Prefix = Rule + "center";
            public const string Add = Prefix;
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
        public static class NotificationSchedules
        {
            public const string Prefix = Rule + "notification-schedules";
            public const string Add = Prefix;
            public const string GetCurrent = Prefix;
            public const string GetById = Prefix + "/{id:int}";
            public const string Update = Prefix + "/{id:int}";
            public const string Delete = Prefix + "/{id:int}";
        }

    }
}
