using System;
using System.Collections.Generic;
using System.Text;

namespace StudentRegistration.BLL.DTOs
{
    public class RegistrationDTO
    {
        public int RegistrationId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int SemesterId { get; set; }
    }
}