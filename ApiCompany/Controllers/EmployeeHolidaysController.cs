using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiCompany.Models;

namespace ApiCompany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeHolidaysController : ControllerBase
    {
        private readonly CompanyContext _context;

        public EmployeeHolidaysController(CompanyContext context)
        {
            _context = context;
        }

        // GET: api/EmployeeHolidays
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeHoliday>>> GetEmployeeHolidays()
        {
            return await _context.EmployeeHolidays.ToListAsync();
        }

        // GET: api/EmployeeHolidays/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeHoliday>> GetEmployeeHoliday(int id)
        {
            var employeeHoliday = await _context.EmployeeHolidays.FindAsync(id);

            if (employeeHoliday == null)
            {
                return NotFound();
            }

            return employeeHoliday;
        }

        // PUT: api/EmployeeHolidays/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployeeHoliday(int id, EmployeeHoliday employeeHoliday)
        {
            if (id != employeeHoliday.Id)
            {
                return BadRequest();
            }

            _context.Entry(employeeHoliday).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeHolidayExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/EmployeeHolidays
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<EmployeeHoliday>> PostEmployeeHoliday(EmployeeHoliday employeeHoliday)
        {
            _context.EmployeeHolidays.Add(employeeHoliday);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEmployeeHoliday", new { id = employeeHoliday.Id }, employeeHoliday);
        }

        // DELETE: api/EmployeeHolidays/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployeeHoliday(int id)
        {
            var employeeHoliday = await _context.EmployeeHolidays.FindAsync(id);
            if (employeeHoliday == null)
            {
                return NotFound();
            }

            _context.EmployeeHolidays.Remove(employeeHoliday);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EmployeeHolidayExists(int id)
        {
            return _context.EmployeeHolidays.Any(e => e.Id == id);
        }
    }
}
