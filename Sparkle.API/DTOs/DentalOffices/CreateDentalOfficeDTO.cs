using System.ComponentModel.DataAnnotations;

namespace Sparkle.API.DTOs.DentalOffices
{
    public class CreateDentalOfficeDTO
    {
        [Required]
        [StringLength(255)]
        public required string Name { get; set; }
    }
}
