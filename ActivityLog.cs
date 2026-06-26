using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityBot
{
    public class ActivityLog
    {
        public DateTime Time { get; set; }
        public string Action { get; set; } = "";

        public override string ToString()
        {
            return $"{Time:G} - {Action}";
        }
        
    }
}
