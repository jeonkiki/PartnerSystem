#nullable disable
using System;

namespace PartnerSystem.Entities
{
    public class PartnerProduct
    {
        public int Id { get; set; }
        public int PartnerId { get; set; }
        public string PartnerName { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public DateTime SaleDate { get; set; }
    }
}