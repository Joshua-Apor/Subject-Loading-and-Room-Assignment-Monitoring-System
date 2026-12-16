
namespace IT13_Room_Assignment_Monitoring_System
{
    /// <summary>
    /// Every module the main shell can host. Used by the dashboard and the
    /// sidebar so both navigate (and check role access) the same way.
    /// </summary>
    public enum NavTarget
    {
        Dashboard,
        FacultySchedule,
        Subjects,
        SubjectOfferings,
        FacultyLoading,
        Rooms,
        Schedules,
        SemHistory,
        Reports,
        ScheduleRejections,
        Users,
        Profile,
        AllSchedules,
    }
}
