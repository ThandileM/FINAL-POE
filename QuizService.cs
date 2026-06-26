using System;
using System.Collections.Generic;
using System.Text;

namespace CyberSecurityBot
{
    public class QuizService
    {
        private static List<QuizQuestion> questions = new List<QuizQuestion>
    {
        new QuizQuestion
        {
            Question = "1. What does HTTPS protect?",
            Options = new List<string>
            {
                "Your internet connection",
                "Website communication",
                "Your WiFi password",
                "USB devices"
            },
            CorrectAnswer = 1,
            Explanation = "HTTPS encrypts communication between your browser and website."
        },

        new QuizQuestion
        {
            Question = "2. Which password is strongest?",
            Options = new List<string>
            {
                "password123",
                "John2005",
                "T#8KLM@Q!",
                "abcdef"
            },
            CorrectAnswer = 2,
            Explanation = "A strong password uses uppercase, lowercase, numbers and symbols."
        },

        new QuizQuestion
        {
            Question = "3. What is phishing?",
            Options = new List<string>
            {
                "Fishing online",
                "Stealing passwords using fake messages",
                "Installing antivirus",
                "Updating software"
            },
            CorrectAnswer = 1,
            Explanation = "Phishing tricks a user into revealing sensitive information."
        },

        new QuizQuestion
        {
            Question = "4. What does VPN stand for?",
            Options = new List<string>
            {
                "Virtual Private Network",
                "Very Personal Network",
                "Virtual Public Node",
                "Verified Private Number"
            },
            CorrectAnswer = 0,
            Explanation = "VPN stands for Virtual Private Network."
        },

        new QuizQuestion
        {
            Question = "5. Which email is most suspicious?",
            Options = new List<string>
            {
                "bank@gmail.com",
                "support@yourbank.com",
                "teacher@school.edu",
                "friend@hotmail.com"
            },
            CorrectAnswer = 0,
            Explanation = "Banks do not use free Gmail addresses."
        },

        new QuizQuestion
        {
            Question = "6. What should you do before clicking a link?",
            Options = new List<string>
            {
                "Click immediately",
                "Verify the sender",
                "Ignore every email",
                "Forward it"
            },
            CorrectAnswer = 1,
            Explanation = "Always verify the sender."
        },

        new QuizQuestion
        {
            Question = "7. Two-factor authentication provides:",
            Options = new List<string>
            {
                "Less security",
                "Extra protection",
                "Faster internet",
                "Free antivirus"
            },
            CorrectAnswer = 1,
            Explanation = "2FA adds another layer of security."
        },

        new QuizQuestion
        {
            Question = "8. Malware is:",
            Options = new List<string>
            {
                "Helpful software",
                "Dangerous software",
                "A web browser",
                "A firewall"
            },
            CorrectAnswer = 1,
            Explanation = "Malware is malicious software."
        },

        new QuizQuestion
        {
            Question = "9. Public WiFi should be used:",
            Options = new List<string>
            {
                "For banking",
                "Without protection",
                "With a VPN",
                "To share passwords"
            },
            CorrectAnswer = 2,
            Explanation = "A VPN protects your data on public WiFi."
        },

        new QuizQuestion
        {
            Question = "10. Why update software?",
            Options = new List<string>
            {
                "To fix security vulnerabilities",
                "To slow the PC",
                "To remove files",
                "No reason"
            },
            CorrectAnswer = 0,
            Explanation = "Updates often patch security vulnerabilities."
        }
    };

        public static QuizQuestion GetQuestion(int index)
        {
            if (index < 0 || index >= questions.Count)
                return null;

            return questions[index];
        }

        public static bool CheckAnswer(int questionIndex, int answer)
        {
            return questions[questionIndex].CorrectAnswer == answer;
        }

        public static int QuestionCount()
        {
            return questions.Count;
        }
    }
}