using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagement.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? CustomerName { get; set; }
        public string? Phone { get; set; }
        public int? Quantity { get; set; }
        public string? Address { get; set; }
        public string? PaymentMethod{ get; set; }
        public decimal? PaymentPrice{ get; set; }
        public string? Description { get; set; }
        public string ImageUrl { get; set; } = null!;
        public bool Checked{  get; set; }
        public bool Approved{  get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
