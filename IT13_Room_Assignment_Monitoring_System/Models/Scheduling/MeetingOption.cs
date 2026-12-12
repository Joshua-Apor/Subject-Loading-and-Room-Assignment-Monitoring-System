using System;

namespace IT13_Room_Assignment_Monitoring_System.Models.Scheduling
{
    public class MeetingOption
    {
        public int MeetingID { get; set; }
        public string DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string DisplayName
        {
            get { return DayOfWeek + " " + DateTime.Today.Add(StartTime).ToString("h:mm tt") + " - " + DateTime.Today.Add(EndTime).ToString("h:mm tt"); }
        }
    }
}
