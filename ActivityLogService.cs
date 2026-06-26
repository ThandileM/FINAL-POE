using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityBot
{
    public static class ActivityLogService
    {
        public static List<ActivityLog> activities = new List<ActivityLog>();

        public static void Add(string action)
        {
            activities.Add(new ActivityLog
            {
                Time = DateTime.Now,
                Action = action
            });
        }
        public static List<ActivityLog> GetActivities()
        {
            return activities
                .OrderByDescending(add => add.Time)
                .Take(10)
                .ToList();
        }
        public static void Clear()
        {
            activities.Clear();
        }
    }
}
