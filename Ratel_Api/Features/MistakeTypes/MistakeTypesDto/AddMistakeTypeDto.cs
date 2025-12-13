namespace Ratel_Api.Features.MistakeTypes.MistakeTypesDto
{
    public class AddMistakeTypeDto
    {
        public string Name { get; set; } = null!;
        public decimal PenaltyPerMistake { get; set; }
    }
}
