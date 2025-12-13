using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities
{
    public class StudentExamMistake
    {
        public int Id { get; set; }

        public int StudentMemorizationExamId { get; set; }
        public StudentMemorizationExam StudentMemorizationExam { get; set; } = null!;

        public int MistakeTypeId { get; set; }
        public MistakeType MistakeType { get; set; } = null!;

        public int Count { get; set; }
    }
}
