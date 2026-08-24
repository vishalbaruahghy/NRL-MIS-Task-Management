using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MIS.Models
{
    public class TaskAssignmentViewModel
    {
        // Use int? so that "-- Select Employee --" (value = "") binds as null
        // and [Required] correctly rejects it
        [Required(ErrorMessage = "Please select an employee.")]
        public int? EmployeeID { get; set; }

        public int MISWorkID { get; set; }

        public List<string> TaskTitles { get; set; }

        public string Description { get; set; }

        public TaskAssignmentViewModel()
        {
            TaskTitles = new List<string>();
        }
    }
}