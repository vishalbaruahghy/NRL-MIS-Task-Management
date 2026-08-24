using System;
using System.Collections.Generic;

namespace MIS.Models
{
    public class EmployeeTaskModel
    {
        public int TaskID { get; set; }
        public string TaskTitle { get; set; }
        public bool IsCompleted { get; set; }
        public string Comment { get; set; }
        public DateTime? DoneDate { get; set; }
    }

    public class EmployeeTaskViewModel
    {
        public string MISPeriod { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public List<EmployeeTaskModel> Tasks { get; set; }

        public EmployeeTaskViewModel()
        {
            Tasks = new List<EmployeeTaskModel>();
        }
    }
}