using System;
using System.Collections.Generic;

namespace MIS.Models
{
    public class SubmissionTaskModel
    {
        public string TaskName { get; set; }
        public bool IsCompleted { get; set; }
        public string Comment { get; set; }
        public DateTime? DoneDate { get; set; }
    }

    public class SubmissionDetailModel
    {
        public string EmployeeName { get; set; }
        public string MISPeriod { get; set; }
        public DateTime? SubmittedDate { get; set; }
        
        public List<SubmissionTaskModel> Tasks { get; set; }

        public int TotalTasks { get; set; }
        public int Completed { get; set; }
        public int Pending { get; set; }
        public string Status { get; set; }

        public SubmissionDetailModel()
        {
            Tasks = new List<SubmissionTaskModel>();
        }
    }
}
