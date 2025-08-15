using TeamTrackr.Model.Enum;

namespace TeamTrackr.Model.Enum
{
    public static class TaskItemStatusExtensions
    {
        public static string ToDisplayStatus(this TaskItemStatus status)
        {
            return status switch
            {
                TaskItemStatus.NotStarted => "Not Started",
                TaskItemStatus.InProgress => "In Progress",
                TaskItemStatus.Completed => "Completed",
                _ => status.ToString()
            };
        }
    }
}