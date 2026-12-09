using System;
using System.Collections.Generic;
using System.Text;

using StudentRegistration.BLL.DTOs;
using StudentRegistration.DAL.Models;
using StudentRegistration.DAL.Repositories;

namespace StudentRegistration.BLL.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IRegistrationRepository _repository;

        public RegistrationService(IRegistrationRepository repository)
        {
            _repository = repository;
        }

        public string RegisterStudent(CreateRegistrationDTO dto)
        {
            if (_repository.StudentExists(dto.StudentId) == false)
            {
                return "Student does not exist";
            }

            if (_repository.CourseExists(dto.CourseId) == false)
            {
                return "Course does not exist";
            }

            if (_repository.SemesterExists(dto.SemesterId) == false)
            {
                return "Semester does not exist";
            }

            if (_repository.RegistrationExists(dto.StudentId,
                dto.CourseId, dto.SemesterId) == true)
            {
                return "Student is already registered";
            }

            Registration registration = new Registration();

            registration.StudentId = dto.StudentId;
            registration.CourseId = dto.CourseId;
            registration.SemesterId = dto.SemesterId;

            _repository.Register(registration);
            _repository.Save();

            return "Registration successful";
        }
    }
}