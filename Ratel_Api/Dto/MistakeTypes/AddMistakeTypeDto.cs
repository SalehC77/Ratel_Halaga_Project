namespace Ratel_Api.Dto.MistakeTypes
{
    public class AddMistakeTypeDto
    {
        public string Name { get; set; } = null!;
        public decimal PenaltyPerMistake { get; set; }
    }
}
