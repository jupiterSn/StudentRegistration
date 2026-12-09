using System;
using System.Collections.Generic;
using System.Text;
using StudentRegistration.DAL.Models;

namespace StudentRegistration.DAL.Repositories
{
    public interface IRegistrationRepository
    {
        IEnumerable<Registration> GetAll();

        Registration? GetById(int id);

        bool StudentExists(int studentId);

        bool CourseExists(int courseId);

        bool SemesterExists(int semesterId);

        bool RegistrationExists(int studentId, int courseId, int semesterId, int id = 0);

        void Register(Registration registration);

        void Delete(Registration registration);

        void Save();
    }
}