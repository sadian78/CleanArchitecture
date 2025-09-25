using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CandleShop.Framework.Domain
{
    public class Error
    {
        public readonly static Error None = new(string.Empty, string.Empty, ErrorType.Failuer);
        public readonly static Error NullValue = new("ErrorNullValue:Empty", "Result Value us null", ErrorType.Failuer);
        public string Code { get; set; }
        public string Description { get; set; }
        public ErrorType Type { get; set; }
        private const string Separator = ":";

        public Error(string code, string description, ErrorType type)
        {
            Code = code;
            Description = description;
            Type = type;
        }
        public override string ToString() => $"{Type}{Separator}{Code}{Separator}{Description}";

        public static Error Failuer(string code, string description) =>
            new Error(code, description, ErrorType.Failuer);

        public static Error NotFound(string code, string description) =>
            new Error(code, description, ErrorType.NotFound);

        public static Error Problem(string code, string description) =>
            new Error(code, description, ErrorType.Problem);

        public static Error Validation(string code, string description) =>
            new Error(code, description, ErrorType.Validation);

        public static Error Confilictd(string code, string description) =>
            new Error(code, description, ErrorType.Confilictd);

    }
}
