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

        public IEnumerable<RegistrationDTO> GetAll()
        {
            var registrations = _repository.GetAll();

            List<RegistrationDTO> result = new List<RegistrationDTO>();

            foreach (var registration in registrations)
            {
                RegistrationDTO dto = new RegistrationDTO();

                dto.RegistrationId = registration.RegistrationId;
                dto.StudentId = registration.StudentId;
                dto.CourseId = registration.CourseId;
                dto.SemesterId = registration.SemesterId;

                result.Add(dto);
            }

            return result;
        }

        public RegistrationDTO? GetById(int id)
        {
            var registration = _repository.GetById(id);

            if (registration == null)
            {
                return null;
            }

            RegistrationDTO dto = new RegistrationDTO();

            dto.RegistrationId = registration.RegistrationId;
            dto.StudentId = registration.StudentId;
            dto.CourseId = registration.CourseId;
            dto.SemesterId = registration.SemesterId;

            return dto;
        }

        public string RegisterStudent(CreateRegistrationDTO dto, out int id)
        {
            id = 0;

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
                dto.CourseId, dto.SemesterId))
            {
                return "Student is already registered";
            }

            Registration registration = new Registration();

            registration.StudentId = dto.StudentId;
            registration.CourseId = dto.CourseId;
            registration.SemesterId = dto.SemesterId;

            _repository.Register(registration);
            _repository.Save();

            id = registration.RegistrationId;

            return "Registration successful";
        }

        public string UpdateRegistration(int id, UpdateRegistrationDTO dto)
        {
            var registration = _repository.GetById(id);

            if (registration == null)
            {
                return "Registration not found";
            }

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
                dto.CourseId, dto.SemesterId, id))
            {
                return "Student is already registered";
            }

            registration.StudentId = dto.StudentId;
            registration.CourseId = dto.CourseId;
            registration.SemesterId = dto.SemesterId;

            _repository.Save();

            return "Update successful";
        }

        public string DeleteRegistration(int id)
        {
            var registration = _repository.GetById(id);

            if (registration == null)
            {
                return "Registration not found";
            }

            _repository.Delete(registration);
            _repository.Save();

            return "Delete successful";
        }
    }
}