using System;
using System.Collections.Generic;
using System.Text;
using StudentRegistration.BLL.DTOs;

namespace StudentRegistration.BLL.Services
{
    public interface IRegistrationService
    {
        IEnumerable<RegistrationDTO> GetAll();

        RegistrationDTO? GetById(int id);

        string RegisterStudent(CreateRegistrationDTO dto, out int id);

        string UpdateRegistration(int id, UpdateRegistrationDTO dto);

        string DeleteRegistration(int id);
    }
}