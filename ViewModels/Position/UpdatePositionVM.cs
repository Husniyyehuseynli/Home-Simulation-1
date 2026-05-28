using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_1.ViewModels.Position
{
 
        public record UpdateEmployeeVM
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Position name is required")]

            [MinLength(2, ErrorMessage = "Position name must be at least 2 characters")]

            [MaxLength(30, ErrorMessage = "Position name cannot exceed 30 characters")]

            public string Name { get; set; }
        }
    }

