namespace Utulek.Api.Dtos
{
    public class CreateAnimalDto
    {
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public int EstimatedAge { get; set; }
        public string IntakeDate { get; set; } = string.Empty;
    }
}
