using System;
using System.Collections.Generic;

namespace UniversityApp.Models
{
    public class Student
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public int Age { get; set; }
        public string Password { get; set; } = "";
        public string StudentNumber { get; set; } = "";
        public string Track { get; set; } = "";
        public int TotalCredits { get; set; }
        public List<string> CurrentCourses { get; set; } = new();
    }

    public class Message
    {
        public string From { get; set; } = "";
        public string To { get; set; } = "";
        public string Body { get; set; } = "";
        public DateTime SentAt { get; set; }
        public bool Starred { get; set; }
        public bool Important { get; set; }
    }

    public class Course
    {
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public int Credits { get; set; }
        public List<string> Students { get; set; } = new();

        public override string ToString()
        {
            return $"{Code} - {Name} ({Credits} cr)";
        }
    }
}