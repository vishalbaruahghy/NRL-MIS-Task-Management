namespace MIS.Models
{
    public class DashboardModel
    {
        public int TotalEmployees { get; set; }

        public int ActiveMIS { get; set; }

        public int AssignedTasks { get; set; }

        public int SubmittedTasks { get; set; }

        public int PendingTasks { get; set; }
    }
}