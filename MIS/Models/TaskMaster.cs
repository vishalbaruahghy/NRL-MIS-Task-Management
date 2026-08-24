using System;

namespace MIS.Models
{
    public class TaskMaster
    {
        public int TaskID { get; set; }

        public int MISWorkID { get; set; }

        public int EmployeeID { get; set; }

        public string TaskTitle { get; set; }

        public string Description { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}