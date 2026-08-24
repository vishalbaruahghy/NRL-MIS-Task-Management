using System;

namespace MIS.Models
{
    public class SubmittedTaskModel
    {
        public int SubmissionID { get; set; }

        public int EmployeeID { get; set; }
        
        public int MISWorkID { get; set; }

        public string EmployeeName { get; set; }

        public string MISPeriod { get; set; }
        public int TotalTasks { get; set; }
        public DateTime SubmittedDate { get; set; }

        public string Status { get; set; }
    }
}