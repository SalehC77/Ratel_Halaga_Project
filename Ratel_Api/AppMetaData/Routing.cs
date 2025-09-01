using System.Data;

namespace Ratel_Api.AppMetaData
{
    public static class Routing
    {
        public const string Root = "api";
        public const string Rule = Root + "/";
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

    }
}
