namespace Utulek.Api.Entities
{
    public class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public int EstimatedAge { get; set; }
        public string IntakeDate { get; set; } = string.Empty;
    }
}
