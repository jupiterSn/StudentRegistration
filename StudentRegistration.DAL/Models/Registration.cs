using System;
using System.Collections.Generic;
using System.Text;

namespace StudentRegistration.DAL.Models
{
    public class Registration
    {
        public int RegistrationId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int SemesterId { get; set; }
        public Student Student { get; set; }
        public Course Course { get; set; }
        public Semester Semester { get; set; }

    }
}
