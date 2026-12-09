using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using StudentRegistration.DAL.Data;
using StudentRegistration.DAL.Models;

namespace StudentRegistration.DAL.Repositories
{
    public class RegistrationRepository : IRegistrationRepository
    {
        private readonly AppDbContext _context;

        public RegistrationRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Registration> GetAll()
        {
            return _context.Registrations.AsNoTracking().ToList();
        }

        public Registration? GetById(int id)
        {
            var registrations = _context.Registrations.ToList();

            foreach (var registration in registrations)
            {
                if (registration.RegistrationId == id)
                {
                    return registration;
                }
            }

            return null;
        }

        public bool StudentExists(int studentId)
        {
            var students = _context.Students.AsNoTracking().ToList();

            foreach (var student in students)
            {
                if (student.StudentId == studentId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool CourseExists(int courseId)
        {
            var courses = _context.Courses.AsNoTracking().ToList();

            foreach (var course in courses)
            {
                if (course.CourseId == courseId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool SemesterExists(int semesterId)
        {
            var semesters = _context.Semesters.AsNoTracking().ToList();

            foreach (var semester in semesters)
            {
                if (semester.SemesterId == semesterId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool RegistrationExists(int studentId, int courseId, int semesterId, int id = 0)
        {
            var registrations = _context.Registrations.AsNoTracking().ToList();

            foreach (var registration in registrations)
            {
                if (registration.StudentId == studentId &&
                    registration.CourseId == courseId &&
                    registration.SemesterId == semesterId &&
                    registration.RegistrationId != id)
                {
                    return true;
                }
            }

            return false;
        }

        public void Register(Registration registration)
        {
            _context.Registrations.Add(registration);
        }

        public void Delete(Registration registration)
        {
            _context.Registrations.Remove(registration);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}