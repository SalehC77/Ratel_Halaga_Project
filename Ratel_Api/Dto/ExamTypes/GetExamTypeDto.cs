using Ratel_Api.Entities;
using System.Linq.Expressions;

namespace Ratel_Api.Dto.ExamTypes
{
    public class GetExamTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Degree { get; set; }
        public static GetExamTypeDto Create(ExamType e)
        {
            return new GetExamTypeDto
            {
                Id = e.Id,
                Name = e.Name ?? string.Empty,
                Degree = e.Degree
            };
        }

        public static readonly Expression<Func<ExamType, GetExamTypeDto>> Selector =
            e => new GetExamTypeDto
            {
                Id = e.Id,
                Name = e.Name,
                Degree = e.Degree
            };
    }
}
