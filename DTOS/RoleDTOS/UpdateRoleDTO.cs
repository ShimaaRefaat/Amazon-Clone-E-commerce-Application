using System.ComponentModel.DataAnnotations;

namespace project.DTOS.RoleDTOS
{
    public class UpdateRoleDTO
    {
        [Required]
        public string RoleName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }

    }
}
