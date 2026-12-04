using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Xunit;

namespace GymManagementSystem.Application.ViewModels.Members
{
    public class EditPlanViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        [Required]
        [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero.")]
        public  decimal Price { get; set; }

        [Required]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationDays { get; set; }

        public string Description { get; set; }
    }
}
