using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GameLuxBPA101.Areas.Admin.ViewModels.Employee
{
    public record UpdateEmployeeVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(30, ErrorMessage = "Name can not exceed 30 characters")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        public string Name { get; set; }


        [Required(ErrorMessage = "Surname is required")]
        [StringLength(30, ErrorMessage = "Surname can not exceed 30 characters")]
        [MinLength(3, ErrorMessage = "Surname must be at least 3 characters")]
        public string Surname { get; set; }


        [Required(ErrorMessage = "Position is required")]
        public int PositionId { get; set; }


        public string? ImageUrl { get; set; }


        public IFormFile? ImageFile { get; set; }
    }
}