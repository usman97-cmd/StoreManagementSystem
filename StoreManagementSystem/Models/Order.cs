namespace StoreManagementSystem.Models
{
    public class Order
    {
        public int OrderID { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; } = 0.00m;

        public string Status { get; set; } = null!;


        // Foreign Key
        public int CustomerID { get; set; }


        // Navigation Property
        public Customer Customer { get; set; } = null!;


        // Navigation Property
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}