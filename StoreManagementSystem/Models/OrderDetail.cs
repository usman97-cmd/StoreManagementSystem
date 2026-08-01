namespace StoreManagementSystem.Models
{
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }


        // Foreign Key
        public int OrderID { get; set; }


        // Navigation Property
        public Order Order { get; set; } = null!;


        // Foreign Key
        public int ProductID { get; set; }


        // Navigation Property
        public Product Product { get; set; } = null!;
    }
}
