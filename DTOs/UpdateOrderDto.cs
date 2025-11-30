using System.ComponentModel.DataAnnotations;

namespace Anyware_Task.DTOs
{
    public class UpdateOrderDto
    {
        [Required]
        public Guid OrderId { get; set; }

        [Required]
        [MinLength(3)]
        public string CustomerName { get; set; }

        [Required]
        [MinLength(2)]
        public string Product { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }
    }
}

