#nullable disable
namespace PartnerSystem.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductType { get; set; }
        public string Name { get; set; }
        public string Article { get; set; }
        public decimal MinPrice { get; set; }
    }
}