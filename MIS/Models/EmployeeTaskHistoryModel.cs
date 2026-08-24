using System;
using System.Collections.Generic;

namespace MIS.Models
{
    public class EmployeeTaskHistoryModel
    {
        public int SubmissionID { get; set; }
        public string MISPeriod { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public string Status { get; set; }
    }
}
