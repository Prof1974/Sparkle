using System.ComponentModel.DataAnnotations;

namespace Sparkle.API.DTOs.Patients
{
    public class UpdatePatientDTO
    {
        [Required]
        [StringLength(255)]
        public required string Name { get; set; }

        [Required]
        [StringLength(255)]
        [EmailAddress]
        public required string Email { get; set; }
    }
}
