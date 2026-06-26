using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityBot
{


    public static class NPLService
    {
        public static string DetectIntent(string input)
        {
            input = input.ToLower();

            //Quiz
            if (input.Contains("quiz") ||
                input.Contains("test me") ||
                input.Contains("game"))

            {
                return "QUIZ";

            }

            //Show tasks
            if (input.Contains("show tasks") ||
                input.Contains("my tasks") ||
                input.Contains("view tasks"))
            {
                return "SHOW_TASKS";
            }

            //Add tasks
            if (input.Contains("add task") ||
                input.Contains("remind me") ||
                input.Contains("remember to"))
            {
                return "ADD_TASKS";
            }

            //Activity Log
            if (input.Contains("activity") ||
                input.Contains("history") ||
                input.Contains("what have you dine"))
            {
                return "ACTIVITY";
            }

            return "CHAT";
        }
    }
}

