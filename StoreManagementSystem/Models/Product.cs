namespace StoreManagementSystem.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }= null!;

        public string Description { get; set; } = null!;

        public decimal Price { get; set; } = 0.00m;

        public int Quantity { get; set; }

        public string Image { get; set; }=null!;


        public int CategoryID { get; set; }

        public Category Category { get; set; } = null!;

        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();


    }
}
