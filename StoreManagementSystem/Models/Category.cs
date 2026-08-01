using System.ComponentModel.DataAnnotations;

namespace StoreManagementSystem.Models
{
    public class Category
    {
        
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = null!;
        public string CategoryDescription { get; set; } = null!;
        public ICollection<Product> products { get; set; } = new List<Product>();


    }
}
