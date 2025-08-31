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

    }
}
