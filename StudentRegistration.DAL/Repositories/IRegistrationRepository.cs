using System;
using System.Collections.Generic;
using System.Text;
using StudentRegistration.DAL.Models;

namespace StudentRegistration.DAL.Repositories
{
    public interface IRegistrationRepository
    {
        bool StudentExists(int studentId);
        bool CourseExists(int courseId);
        bool SemesterExists(int semesterId);
        bool RegistrationExists(int studentId, int courseId, int semesterId);
        void Register(Registration registration);
        void Save();
    }
}