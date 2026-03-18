#nullable disable
namespace PartnerSystem.Entities
{
    public class MaterialType
    {
        public int Id { get; set; }
        public string TypeName { get; set; }
        public decimal DefectPercent { get; set; } // Например 0.10 = 0.10%
    }
}