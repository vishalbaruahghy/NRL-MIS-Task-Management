namespace MIS.Models
{
    public class EmployeeDashboardModel
    {
        public string FullName { get; set; }

        public string CurrentMIS { get; set; }

        public int TotalAssigned { get; set; }

        public int Completed { get; set; }

        public int Pending { get; set; }

        public bool DraftSaved { get; set; }

        public string SubmissionStatus { get; set; }
    }
}