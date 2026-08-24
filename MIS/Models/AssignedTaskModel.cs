using System;

namespace MIS.Models
{
    public class AssignedTaskModel
    {
        public int TaskID { get; set; }

        public string MISPeriod { get; set; }

        public string FullName { get; set; }

        public string TaskTitle { get; set; }

        public bool IsActive { get; set; }     

        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}