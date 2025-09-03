using System.Data;

namespace Ratel_Api.AppMetaData
{
    public static class Routing
    {
        public const string Root = "api";
        public const string Rule = Root + "/";
        public static class Users
        {
            public const string Prefix = Rule + "users";

            public const string Add = Prefix + "/add";
            public const string GetAll = Prefix + "/get-all";
            public const string GetById = Prefix + "/get-by-id/{id}";
            public const string Update = Prefix + "/update/{id}";
            public const string Delete = Prefix + "/delete/{id}";
            public const string Details = Prefix + "/details/{id}";

        }
        public static class Students
        {
            public const string Prefix = Rule + "students";

            public const string Add = Prefix + "/add";
            public const string GetAll = Prefix + "/get-all";
            public const string GetById = Prefix + "/get-by-id/{id:int}";
            public const string Update = Prefix + "/update/{id:int}";
            public const string Delete = Prefix + "/delete/{id:int}";
        }
        public static class Halaqas
        {
            public const string Prefix = Rule + "halaqas";

            public const string Add = Prefix + "/add";
            public const string GetAll = Prefix + "/get-all";
            public const string GetById = Prefix + "/get-by-id/{id:int}";
            public const string Update = Prefix + "/update/{id:int}";
            public const string Delete = Prefix + "/delete/{id:int}";
            public const string Details = Prefix + "/details/{id:int}";
            public const string Exists = Prefix + "/exists/{id:int}";
        }
        public static class Manhajs
        {
            public const string Prefix = Rule+"manhajs";
            public const string Add = Prefix + "/add";
            public const string GetAll = Prefix + "/get-all";
            public const string GetById = Prefix + "/get-by-id/{id:int}";
            public const string Update = Prefix + "/update/{id:int}";
            public const string Delete = Prefix + "/delete/{id:int}";
            public const string Details = Prefix + "/details/{id:int}";
            public const string Exists = Prefix + "/exists/{id:int}";
        }
        public static class MemorizationPaths
        {
            public const string Prefix = Rule+"memorization-paths";
            public const string Add = "add";
            public const string GetAll = "get-all";
            public const string GetById = "get-by-id/{id:int}";
            public const string Update = "update/{id:int}";
            public const string Delete = "delete/{id:int}";
            public const string Details = "details/{id:int}";
            public const string Exists = "exists/{id:int}";
        }
        public static class Roles
        {
            public const string Prefix = Rule + "roles";

            public const string Add = "add";
            public const string GetAll = "get-all";
            public const string GetById = "get-by-id/{id}";
            public const string Update = "update/{id}";
            public const string Delete = "delete/{id}";
        }
        public static class Attendance
        {
            public const string Prefix = Rule + "attendance";

            public const string AddStudentEval = Prefix + "/student/add";
            public const string UpdateStudentEval = Prefix + "/student/update/{id:int}";
            public const string GetStudentEval = Prefix + "/student/get/{id:int}";
            public const string GetStudentsDaily = Prefix + "/student/daily/{halaqaId:int}/{date:datetime?}";

            public const string AddTeacherAttendance = Prefix + "/teacher/add";
            public const string UpdateTeacherAttendance = Prefix + "/teacher/update/{id:int}";
            public const string GetTeacherDaily = Prefix + "/teacher/daily/{date:datetime?}";
        }

        public static class Exams
        {
            public const string Prefix = Rule + "exams";

            public const string Prepare = Prefix + "/prepare";
            public const string Save = Prefix + "/save";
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

    }
}
