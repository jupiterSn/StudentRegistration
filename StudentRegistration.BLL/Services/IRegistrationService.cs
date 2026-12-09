using System;
using System.Collections.Generic;
using System.Text;
using StudentRegistration.BLL.DTOs;

namespace StudentRegistration.BLL.Services
{
    public interface IRegistrationService
    {
        string RegisterStudent(CreateRegistrationDTO dto);
    }
}