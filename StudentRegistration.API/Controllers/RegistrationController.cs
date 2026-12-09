using Microsoft.AspNetCore.Mvc;
using StudentRegistration.BLL.DTOs;
using StudentRegistration.BLL.Services;

namespace StudentRegistration.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _service;

        public RegistrationController(IRegistrationService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var registration = _service.GetById(id);

            if (registration == null)
            {
                return NotFound();
            }

            return Ok(registration);
        }

        [HttpPost]
        public IActionResult Register(CreateRegistrationDTO dto)
        {
            int id;

            string result = _service.RegisterStudent(dto, out id);

            if (result == "Registration successful")
            {
                return CreatedAtAction(nameof(GetById),
                    new { id = id }, _service.GetById(id));
            }

            if (result == "Student is already registered")
            {
                return Conflict(result);
            }

            return BadRequest(result);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateRegistrationDTO dto)
        {
            string result = _service.UpdateRegistration(id, dto);

            if (result == "Update successful")
            {
                return NoContent();
            }

            if (result == "Registration not found")
            {
                return NotFound(result);
            }

            if (result == "Student is already registered")
            {
                return Conflict(result);
            }

            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            string result = _service.DeleteRegistration(id);

            if (result == "Registration not found")
            {
                return NotFound(result);
            }

            return NoContent();
        }
    }
}