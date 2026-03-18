#nullable disable
namespace PartnerSystem.Entities
{
    public class Partner
    {
        public int Id { get; set; }
        public string PartnerType { get; set; }
        public string Name { get; set; }
        public string Director { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Inn { get; set; }
        public int Rating { get; set; }

        public string Discount => GetDiscountByVolume(TotalSalesVolume);
        public decimal TotalSalesVolume { get; set; } 

        private string GetDiscountByVolume(decimal volume)
        {
            if (volume >= 300000) return "15%";
            if (volume >= 50000) return "10%";
            if (volume >= 10000) return "5%";
            return "0%";
        }
    }
}