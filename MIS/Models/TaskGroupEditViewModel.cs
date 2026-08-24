using System.Collections.Generic;

namespace MIS.Models
{
    /// <summary>
    /// Used for editing all tasks assigned to one employee in one MIS period
    /// </summary>
    public class TaskGroupEditViewModel
    {
        public int MISWorkID { get; set; }

        public int EmployeeID { get; set; }

        public string EmployeeName { get; set; }

        public string Description { get; set; }

        /// <summary>
        /// Original comma-separated IDs of the tasks in this group (used to detect deletions)
        /// </summary>
        public string OriginalIDs { get; set; }

        /// <summary>
        /// Each item represents one task row (existing: TaskID > 0, new: TaskID = 0)
        /// </summary>
        public List<TaskEditItem> Tasks { get; set; }

        public TaskGroupEditViewModel()
        {
            Tasks = new List<TaskEditItem>();
        }
    }

    public class TaskEditItem
    {
        /// <summary>0 means new (to be inserted)</summary>
        public int TaskID { get; set; }

        public string TaskTitle { get; set; }
    }
}
