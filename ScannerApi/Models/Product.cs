using System.ComponentModel.DataAnnotations;

namespace BarcodeScannerApi.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Required]
        public string Barcode { get; set; }

        public decimal Price { get; set; }
    }
}