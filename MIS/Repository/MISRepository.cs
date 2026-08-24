using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;  
using System.Linq;
using MIS.DAL;
using MIS.Models;

namespace MIS.Repository
{
    public class MISRepository
    {
        DBHelper db = new DBHelper();

        // ==========================================
        // LOGIN
        // ==========================================
        public UserMaster Login(UserMaster user)
        {
            UserMaster obj = null;

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            // Only one login option
            cmd.Parameters.AddWithValue("@opt", "1");

            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Password", user.Password);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj = new UserMaster();

                obj.UserID = Convert.ToInt32(dr["UserID"]);
                obj.Username = dr["Username"].ToString();
                obj.UserType = dr["UserType"].ToString();
            }

            dr.Close();
            db.CloseConnection();

            return obj;
        }

        // ==========================================
        // GET ADMIN NAME
        // ==========================================
        public string GetAdminName(int userId)
        {
            string adminName = "";

            SqlCommand cmd = new SqlCommand(
                "SELECT FullName FROM AdminMaster WHERE UserID=@UserID",
                db.GetConnection());

            cmd.Parameters.AddWithValue("@UserID", userId);

            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                adminName = result.ToString();
            }

            db.CloseConnection();

            return adminName;
        }

        // ==========================================
        // DASHBOARD COUNTS
        // ==========================================
        public DashboardModel GetDashboardCounts()
        {
            DashboardModel obj = new DashboardModel();

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "20");

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj.TotalEmployees = Convert.ToInt32(dr["TotalEmployees"]);
                obj.ActiveMIS = Convert.ToInt32(dr["ActiveMIS"]);
                obj.AssignedTasks = Convert.ToInt32(dr["AssignedTasks"]);
            }

            dr.Close();
            db.CloseConnection();

            // Override incorrect SubmittedTasks and PendingTasks logic from DB
            var submittedList = GetSubmittedTasks();
            if (submittedList != null)
            {
                obj.SubmittedTasks = submittedList.Sum(x => x.TotalTasks);
            }
            obj.PendingTasks = obj.AssignedTasks - obj.SubmittedTasks;
            
            // Ensure it doesn't go below zero just in case
            if (obj.PendingTasks < 0) obj.PendingTasks = 0;

            return obj;
        }

        // ==========================================
        // ADD MIS REPORTING PERIOD
        // ==========================================
        public bool AddMISPeriod(MISWorkMaster mis)
        {
            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "40");
            cmd.Parameters.AddWithValue("@Title", mis.Title);
            cmd.Parameters.AddWithValue("@FromDate", mis.FromDate);
            cmd.Parameters.AddWithValue("@ToDate", mis.ToDate);
            cmd.Parameters.AddWithValue("@Status", mis.Status);
            cmd.Parameters.AddWithValue("@CreatedBy", mis.CreatedBy);

            SqlDataReader dr = cmd.ExecuteReader();

            bool status = false;

            if (dr.Read())
            {
                status = Convert.ToInt32(dr["Result"]) == 1;
            }

            dr.Close();
            db.CloseConnection();

            return status;
        }
        public List<MISWorkMaster> GetMISPeriods()
        {
            List<MISWorkMaster> list = new List<MISWorkMaster>();

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "41");

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                MISWorkMaster obj = new MISWorkMaster();

                obj.MISWorkID = Convert.ToInt32(dr["MISWorkID"]);
                obj.Title = dr["Title"].ToString();
                obj.FromDate = Convert.ToDateTime(dr["FromDate"]);
                obj.ToDate = Convert.ToDateTime(dr["ToDate"]);
                obj.Status = dr["Status"].ToString();
                obj.CreatedBy = Convert.ToInt32(dr["CreatedBy"]);
                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                list.Add(obj);
            }

            dr.Close();
            db.CloseConnection();

            return list;
        }
        public MISWorkMaster GetMISPeriodByID(int id)
        {
            MISWorkMaster obj = null;

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "42");
            cmd.Parameters.AddWithValue("@MISWorkID", id);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj = new MISWorkMaster();

                obj.MISWorkID = Convert.ToInt32(dr["MISWorkID"]);
                obj.Title = dr["Title"].ToString();
                obj.FromDate = Convert.ToDateTime(dr["FromDate"]);
                obj.ToDate = Convert.ToDateTime(dr["ToDate"]);
                obj.Status = dr["Status"].ToString();
            }

            dr.Close();
            db.CloseConnection();

            return obj;
        }
        public bool UpdateMISPeriod(MISWorkMaster mis)
        {
            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "43");
            cmd.Parameters.AddWithValue("@MISWorkID", mis.MISWorkID);
            cmd.Parameters.AddWithValue("@Title", mis.Title);
            cmd.Parameters.AddWithValue("@FromDate", mis.FromDate);
            cmd.Parameters.AddWithValue("@ToDate", mis.ToDate);
            cmd.Parameters.AddWithValue("@Status", mis.Status);

            SqlDataReader dr = cmd.ExecuteReader();

            bool status = false;

            if (dr.Read())
            {
                status = Convert.ToInt32(dr["Result"]) == 1;
            }

            dr.Close();
            db.CloseConnection();

            return status;
        }
        public bool DeleteMISPeriod(int id)
        {
            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "44");
            cmd.Parameters.AddWithValue("@MISWorkID", id);

            SqlDataReader dr = cmd.ExecuteReader();

            bool status = false;

            if (dr.Read())
            {
                status = Convert.ToInt32(dr["Result"]) == 1;
            }

            dr.Close();
            db.CloseConnection();

            return status;
        }
        public bool OpenMISPeriod(int id)
        {
            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "45");
            cmd.Parameters.AddWithValue("@MISWorkID", id);

            SqlDataReader dr = cmd.ExecuteReader();

            bool status = false;

            if (dr.Read())
            {
                status = Convert.ToInt32(dr["Result"]) == 1;
            }

            dr.Close();
            db.CloseConnection();

            return status;
        }
        // ==========================================
        // GET OPEN MIS ID
        // ==========================================
        public int GetOpenMISID()
        {
            int misWorkID = 0;

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "50");

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                misWorkID = Convert.ToInt32(dr["MISWorkID"]);
            }

            dr.Close();
            db.CloseConnection();

            return misWorkID;
        }
        // ==========================================
        // GET OPEN MIS PERIOD
        // ==========================================
        public List<SelectListItem> GetOpenMIS()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "51");

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new SelectListItem
                {
                    Value = dr["MISWorkID"].ToString(),
                    Text = dr["Title"].ToString()
                });
            }

            dr.Close();
            db.CloseConnection();

            return list;
        }
        // ==========================================
        // GET EMPLOYEE LIST
        // ==========================================
        public List<SelectListItem> GetEmployees()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "52");

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new SelectListItem
                {
                    Value = dr["EmployeeID"].ToString(),
                    Text = dr["FullName"].ToString()
                });
            }

            dr.Close();
            db.CloseConnection();

            return list;
        }
        // ==========================================
        // ASSIGN WEEKLY TASK
        // ==========================================
        public bool AssignMultipleTasks(TaskAssignmentViewModel model, int createdBy, out string message)
        {
            message = "";
            bool status = true;

            foreach (string title in model.TaskTitles)
            {
                if (string.IsNullOrWhiteSpace(title))
                    continue;

                DBHelper taskDb = new DBHelper();

                try
                {
                    SqlCommand cmd = new SqlCommand("dbo.sp_MIS", taskDb.GetConnection());

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@opt", "53");
                    cmd.Parameters.AddWithValue("@MISWorkID", model.MISWorkID);
                    cmd.Parameters.AddWithValue("@EmployeeID", model.EmployeeID.Value);
                    cmd.Parameters.AddWithValue("@TaskTitle", title.Trim());

                    if (string.IsNullOrWhiteSpace(model.Description))
                        cmd.Parameters.AddWithValue("@Description", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@Description", model.Description);

                    cmd.Parameters.AddWithValue("@CreatedBy", createdBy);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            bool result = Convert.ToInt32(dr["Result"]) == 1;
                            message = dr["Message"].ToString();

                            if (!result)
                            {
                                status = false;
                                break;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    status = false;
                    message = ex.Message;
                    break;
                }
                finally
                {
                    taskDb.CloseConnection();
                }
            }

            return status;
        }
        // ==========================================
        // GET ASSIGNED TASK LIST
        // ==========================================
        public List<AssignedTaskModel> GetAssignedTasks()
        {
            List<AssignedTaskModel> list = new List<AssignedTaskModel>();

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "54");

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                AssignedTaskModel obj = new AssignedTaskModel();

                obj.TaskID = Convert.ToInt32(dr["TaskID"]);
                obj.MISPeriod = dr["MISPeriod"].ToString();
                obj.FullName = dr["FullName"].ToString();
                obj.TaskTitle = dr["TaskTitle"].ToString();

                // NEW
                obj.IsActive = Convert.ToBoolean(dr["IsActive"]);

                obj.Description = dr["Description"].ToString();
                obj.CreatedDate = Convert.ToDateTime(dr["CreatedDate"]);

                list.Add(obj);
            }

            dr.Close();
            db.CloseConnection();

            return list;
        }
        // ==========================================
        // GET TASK BY ID
        // ==========================================
        public TaskMaster GetTaskByID(int id)
        {
            TaskMaster obj = null;

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "55");
            cmd.Parameters.AddWithValue("@TaskID", id);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj = new TaskMaster();

                obj.TaskID = Convert.ToInt32(dr["TaskID"]);
                obj.MISWorkID = Convert.ToInt32(dr["MISWorkID"]);
                obj.EmployeeID = Convert.ToInt32(dr["EmployeeID"]);
                obj.TaskTitle = dr["TaskTitle"].ToString();
                obj.Description = dr["Description"].ToString();
            }

            dr.Close();
            db.CloseConnection();

            return obj;
        }
        // ==========================================
        // UPDATE ASSIGNED TASK
        // ==========================================
        public bool UpdateTask(TaskMaster task)
        {
            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "56");
            cmd.Parameters.AddWithValue("@TaskID", task.TaskID);
            cmd.Parameters.AddWithValue("@EmployeeID", task.EmployeeID);
            cmd.Parameters.AddWithValue("@TaskTitle", task.TaskTitle);
            cmd.Parameters.AddWithValue("@Description", task.Description);

            SqlDataReader dr = cmd.ExecuteReader();

            bool status = false;
            string message = "";

            if (dr.Read())
            {
                status = Convert.ToInt32(dr["Result"]) == 1;
                message = dr["Message"].ToString();
            }

            dr.Close();
            db.CloseConnection();

            return status;
        }


        //==================================================
        // EMPLOYEE DASHBOARD
        //==================================================
        public EmployeeDashboardModel GetEmployeeDashboard(int employeeId)
        {
            EmployeeDashboardModel model = new EmployeeDashboardModel();

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "70");
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                model.CurrentMIS = dr["CurrentMIS"].ToString();
                model.TotalAssigned = Convert.ToInt32(dr["TotalAssigned"]);
                model.Completed = Convert.ToInt32(dr["Completed"]);
                model.Pending = Convert.ToInt32(dr["Pending"]);
                model.DraftSaved = Convert.ToBoolean(dr["DraftSaved"]);
                model.SubmissionStatus = dr["SubmissionStatus"].ToString();
            }

            dr.Close();

            SqlCommand cmdName = new SqlCommand("SELECT * FROM EmployeeMaster WHERE EmployeeID = @EmployeeID", db.GetConnection());
            cmdName.Parameters.AddWithValue("@EmployeeID", employeeId);
            SqlDataReader drName = cmdName.ExecuteReader();
            if (drName.Read())
            {
                // Try different common column names for the employee's name
                if (Enumerable.Range(0, drName.FieldCount).Any(i => drName.GetName(i).Equals("FullName", StringComparison.OrdinalIgnoreCase)))
                    model.FullName = drName["FullName"].ToString();
                else if (Enumerable.Range(0, drName.FieldCount).Any(i => drName.GetName(i).Equals("EmployeeName", StringComparison.OrdinalIgnoreCase)))
                    model.FullName = drName["EmployeeName"].ToString();
                else if (Enumerable.Range(0, drName.FieldCount).Any(i => drName.GetName(i).Equals("EmpName", StringComparison.OrdinalIgnoreCase)))
                    model.FullName = drName["EmpName"].ToString();
                else if (Enumerable.Range(0, drName.FieldCount).Any(i => drName.GetName(i).Equals("FirstName", StringComparison.OrdinalIgnoreCase)))
                    model.FullName = drName["FirstName"].ToString() + " " + drName["LastName"].ToString();
                else
                    model.FullName = "Unknown (Check DB Columns)";
            }
            drName.Close();
            db.CloseConnection();

            // Override incorrect counts by calculating from actual tasks
            var employeeTasks = GetEmployeeTasks(employeeId);
            if (employeeTasks != null && employeeTasks.Tasks != null && employeeTasks.Tasks.Count > 0)
            {
                model.TotalAssigned = employeeTasks.Tasks.Count;
                model.Completed = employeeTasks.Tasks.Count(t => t.IsCompleted);
                model.Pending = model.TotalAssigned - model.Completed;
            }
            else
            {
                // Fallback to ensuring pending math is at least correct if no tasks found
                model.Pending = model.TotalAssigned - model.Completed;
                if (model.Pending < 0) model.Pending = 0;
            }

            return model;
        }

        //=============================================
        // CHECK IF ALREADY SUBMITTED
        //=============================================
        public bool IsAlreadySubmitted(int employeeId)
        {
            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "83");
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

            bool result = Convert.ToBoolean(cmd.ExecuteScalar());

            db.CloseConnection();

            return result;
        }

        //=============================================
        // GET TASK HISTORY
        //=============================================
        public List<EmployeeTaskHistoryModel> GetTaskHistory(int employeeId)
        {
            List<EmployeeTaskHistoryModel> list = new List<EmployeeTaskHistoryModel>();
            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@opt", "84"); // As instructed
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                EmployeeTaskHistoryModel item = new EmployeeTaskHistoryModel();

                item.MISPeriod = dr["MISPeriod"].ToString();

                if (dr["SubmittedDate"] != DBNull.Value)
                {
                    item.SubmittedDate = Convert.ToDateTime(dr["SubmittedDate"]);
                }

                item.TotalTasks = Convert.ToInt32(dr["TotalTasks"]);
                item.CompletedTasks = Convert.ToInt32(dr["CompletedTasks"]);
                item.PendingTasks = Convert.ToInt32(dr["PendingTasks"]);
                item.Status = dr["Status"].ToString();

                list.Add(item);
            }
            db.CloseConnection();

            return list;
        }
        //=============================================
        // GET EMPLOYEE TASKS
        //=============================================
        public EmployeeTaskViewModel GetEmployeeTasks(int employeeId)
        {
            EmployeeTaskViewModel model = new EmployeeTaskViewModel();

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "71");
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                if (string.IsNullOrEmpty(model.MISPeriod))
                {
                    model.MISPeriod = dr["MISPeriod"].ToString();
                    
                    // Check if FromDate and ToDate columns exist before reading to avoid crashes if SP is not updated yet
                    if (Enumerable.Range(0, dr.FieldCount).Any(i => dr.GetName(i) == "FromDate"))
                    {
                        model.FromDate = dr["FromDate"] != DBNull.Value ? Convert.ToDateTime(dr["FromDate"]) : DateTime.MinValue;
                        model.ToDate = dr["ToDate"] != DBNull.Value ? Convert.ToDateTime(dr["ToDate"]) : DateTime.MaxValue;
                    }
                }

                EmployeeTaskModel task = new EmployeeTaskModel();

                task.TaskID = Convert.ToInt32(dr["TaskID"]);
                task.TaskTitle = dr["TaskTitle"].ToString();
                task.Comment = dr["Comment"].ToString();

                if (dr["DoneDate"] != DBNull.Value)
                    task.DoneDate = Convert.ToDateTime(dr["DoneDate"]);

                task.IsCompleted = Convert.ToBoolean(dr["IsCompleted"]);

                model.Tasks.Add(task);
            }

            dr.Close();
            db.CloseConnection();

            // Fallback: If SP did not return FromDate/ToDate, fetch them from the open MIS period
            if (model.FromDate == DateTime.MinValue || model.FromDate.Year < 2000)
            {
                int openMISID = GetOpenMISID();
                if (openMISID > 0)
                {
                    MISWorkMaster mis = GetMISPeriodByID(openMISID);
                    if (mis != null)
                    {
                        model.FromDate = mis.FromDate;
                        model.ToDate = mis.ToDate;
                        if (string.IsNullOrEmpty(model.MISPeriod))
                        {
                            model.MISPeriod = mis.Title;
                        }
                    }
                }
            }

            return model;
        }
        //==================================================
        // SAVE EMPLOYEE TASKS (Draft / Submitted)
        //==================================================
        public bool SaveEmployeeTasks(EmployeeTaskViewModel model, int employeeId, string saveType)
        {
            bool status = true;

            foreach (var task in model.Tasks)
            {
                SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@opt", saveType == "Draft" ? "72" : "73");

                cmd.Parameters.AddWithValue("@TaskID", task.TaskID);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

                cmd.Parameters.AddWithValue("@Comment",
                    string.IsNullOrWhiteSpace(task.Comment)
                    ? (object)DBNull.Value
                    : task.Comment);

                cmd.Parameters.AddWithValue("@DoneDate",
                    task.DoneDate.HasValue
                    ? (object)task.DoneDate.Value
                    : DBNull.Value);

                cmd.Parameters.AddWithValue("@SaveType", saveType);

                cmd.Parameters.AddWithValue("@Status", saveType);

                cmd.Parameters.AddWithValue("@IsCompleted", task.IsCompleted);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    status = Convert.ToInt32(dr["Result"]) == 1;
                }

                dr.Close();
                db.CloseConnection();

                if (!status)
                    return false;
            }

            return true;
        }

        //==================================================
        // CHECK SUBMISSION DATE
        //==================================================
        public bool IsSubmissionOpen(int employeeId)
        {
            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "74");
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

            object result = cmd.ExecuteScalar();

            db.CloseConnection();

            if (result == null)
                return false;

            return Convert.ToBoolean(result);
        }

        //==================================================
        // GET EMPLOYEE ID FROM USER ID
        //==================================================
        public int GetEmployeeID(int userId)
        {
            int employeeId = 0;

            SqlCommand cmd = new SqlCommand(
                "SELECT EmployeeID FROM EmployeeMaster WHERE UserID=@UserID",
                db.GetConnection());

            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@UserID", userId);

            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                employeeId = Convert.ToInt32(result);
            }

            db.CloseConnection();

            return employeeId;
        }
        //==================================================
        // ADMIN : GET SUBMITTED TASKS
        //==================================================
        public List<SubmittedTaskModel> GetSubmittedTasks()
        {
            List<SubmittedTaskModel> list = new List<SubmittedTaskModel>();

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "81");

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                SubmittedTaskModel model = new SubmittedTaskModel();

                model.SubmissionID = Convert.ToInt32(dr["SubmissionID"]);
                model.EmployeeID = Convert.ToInt32(dr["EmployeeID"]);
                
                // Add the new MISWorkID mapping as requested
                if (Enumerable.Range(0, dr.FieldCount).Any(i => dr.GetName(i).Equals("MISWorkID", StringComparison.OrdinalIgnoreCase)))
                {
                    model.MISWorkID = Convert.ToInt32(dr["MISWorkID"]);
                }

                model.EmployeeName = dr["EmployeeName"].ToString();
                model.MISPeriod = dr["MISPeriod"].ToString();
                model.TotalTasks = Convert.ToInt32(dr["TotalTasks"]);

                model.SubmittedDate = Convert.ToDateTime(dr["SubmittedDate"]);
                model.Status = dr["Status"].ToString();

                list.Add(model);
            }

            dr.Close();
            db.CloseConnection();

            // Calculate the actual assigned tasks to override the incorrect DB count
            var allAssignedTasks = GetAssignedTasks();
            foreach (var model in list)
            {
                int actualCount = allAssignedTasks.Count(t => t.FullName == model.EmployeeName && t.MISPeriod == model.MISPeriod);
                if (actualCount > 0)
                {
                    model.TotalTasks = actualCount;
                }
            }

            return list;
        }

        // ==========================================
        // ADMIN : GET SUBMISSION DETAILS
        // ==========================================
        public SubmissionDetailModel GetSubmissionDetails(int employeeId, int misWorkId)
        {
            SubmissionDetailModel model = new SubmissionDetailModel();

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@opt", "82");
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
            cmd.Parameters.AddWithValue("@MISWorkID", misWorkId);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                // Populate parent info on the first row
                if (string.IsNullOrEmpty(model.EmployeeName))
                {
                    model.EmployeeName = dr["EmployeeName"].ToString();
                    model.MISPeriod = dr["MISPeriod"].ToString();
                    if (dr["SubmittedDate"] != DBNull.Value)
                        model.SubmittedDate = Convert.ToDateTime(dr["SubmittedDate"]);

                    // Default fallback if Status isn't returned by opt=82
                    if (Enumerable.Range(0, dr.FieldCount).Any(i => dr.GetName(i).Equals("Status", StringComparison.OrdinalIgnoreCase)))
                        model.Status = dr["Status"].ToString();
                    else
                        model.Status = "Submitted";
                }

                // Read each task row directly from the submitted record
                model.Tasks.Add(new SubmissionTaskModel
                {
                    TaskName    = dr["TaskTitle"].ToString(),
                    IsCompleted = Convert.ToBoolean(dr["IsCompleted"]),
                    Comment     = dr["Comment"] == DBNull.Value ? "" : dr["Comment"].ToString(),
                    DoneDate    = dr["DoneDate"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(dr["DoneDate"])
                });
            }

            dr.Close();
            db.CloseConnection();



            // Calculate totals
            model.TotalTasks = model.Tasks.Count;
            model.Completed = model.Tasks.Count(t => t.IsCompleted);
            model.Pending = model.TotalTasks - model.Completed;

            return model;
        }
        // ==========================================
        // GET TASK FOR EDITING (with Employee, MIS Period, HasStarted)
        // ==========================================
        public EditTaskModel GetEditTaskByID(int taskId)
        {
            EditTaskModel obj = null;

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "57");
            cmd.Parameters.AddWithValue("@TaskID", taskId);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj = new EditTaskModel();

                obj.TaskID = Convert.ToInt32(dr["TaskID"]);
                obj.TaskTitle = dr["TaskTitle"].ToString();

                obj.Description = dr["Description"] != DBNull.Value
                                    ? dr["Description"].ToString()
                                    : "";

                obj.Status = Convert.ToBoolean(dr["IsActive"])
                                ? "Active"
                                : "Inactive";

                obj.EmployeeName = dr["EmployeeName"].ToString();
                obj.MISPeriod = dr["MISPeriod"].ToString();

                obj.HasStarted = Convert.ToBoolean(dr["IsStarted"]);
            }

            dr.Close();
            db.CloseConnection();

            return obj;
        }

        // ==========================================
        // UPDATE TASK (EditTaskModel) — with status business rule
        // ==========================================
        public bool UpdateTask(EditTaskModel model, out string message)
        {
            message = "";

            SqlCommand cmd = new SqlCommand("dbo.sp_MIS", db.GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@opt", "58");
            cmd.Parameters.AddWithValue("@TaskID", model.TaskID);
            cmd.Parameters.AddWithValue("@TaskTitle", model.TaskTitle ?? "");
            cmd.Parameters.AddWithValue("@Description",
                string.IsNullOrWhiteSpace(model.Description)
                    ? (object)DBNull.Value
                    : model.Description);
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value =
            model.Status == "Active";

            SqlDataReader dr = cmd.ExecuteReader();

            bool status = false;

            if (dr.Read())
            {
                status  = Convert.ToInt32(dr["Result"]) == 1;
                message = dr["Message"].ToString();
            }

            dr.Close();
            db.CloseConnection();

            return status;
        }
    }
}
