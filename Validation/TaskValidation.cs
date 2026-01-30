namespace task_managementAPI.Validation
{
    public static class TaskValidation
    {
        public static readonly string[] AllowedStatus = { "New", "InProgress", "Completed" };

        public static bool IsValidStatus(string status)
        {
            return AllowedStatus.Contains(status);
        }

        public static bool IsDueDateValid(DateTime? dueDate)
        {
            if (dueDate == null) return true;
            return dueDate.Value.Date >= DateTime.UtcNow.Date;
        }
    }
}
