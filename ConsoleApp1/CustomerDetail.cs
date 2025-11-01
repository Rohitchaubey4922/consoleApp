using System.ComponentModel.DataAnnotations;

namespace CustomerCRUDApp
{
    public class CustomerDetail
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public int? PinCode { get; set; }

        [Required]
        public double? Balance { get; set; }
    }
}
