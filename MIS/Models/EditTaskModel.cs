namespace MIS.Models
{
    public class EditTaskModel
    {
        // Primary key
        public int TaskID { get; set; }

        // Read-only display fields (shown in the form but not editable)
        public string EmployeeName { get; set; }
        public string MISPeriod { get; set; }

        // Editable fields
        public string TaskTitle { get; set; }
        public string Description { get; set; }

        // "Active" or "Inactive"
        public string Status { get; set; }

        // True if the employee has already started working on this task
        // Used to enforce: cannot change Active → Inactive once started
        public bool HasStarted { get; set; }
    }
}