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
    public class CanbanColumnCoontroller : ControllerBase
    {
        private readonly CompanyContext _context;

        public CanbanColumnCoontroller(CompanyContext context)
        {
            _context = context;
        }

        // GET: api/CanbanColumnCoontroller
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CanbanColumn>>> GetCanbanColumns()
        {
            return await _context.CanbanColumns.ToListAsync();
        }

        // GET: api/CanbanColumnCoontroller/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CanbanColumn>> GetCanbanColumn(int id)
        {
            var canbanColumn = await _context.CanbanColumns.FindAsync(id);

            if (canbanColumn == null)
            {
                return NotFound();
            }

            return canbanColumn;
        }

        // PUT: api/CanbanColumnCoontroller/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCanbanColumn(int id, CanbanColumn canbanColumn)
        {
            if (id != canbanColumn.Id)
            {
                return BadRequest();
            }

            _context.Entry(canbanColumn).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CanbanColumnExists(id))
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

        // POST: api/CanbanColumnCoontroller
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CanbanColumn>> PostCanbanColumn(CanbanColumn canbanColumn)
        {
            _context.CanbanColumns.Add(canbanColumn);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCanbanColumn", new { id = canbanColumn.Id }, canbanColumn);
        }

        // DELETE: api/CanbanColumnCoontroller/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCanbanColumn(int id)
        {
            var canbanColumn = await _context.CanbanColumns.FindAsync(id);
            if (canbanColumn == null)
            {
                return NotFound();
            }

            _context.CanbanColumns.Remove(canbanColumn);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CanbanColumnExists(int id)
        {
            return _context.CanbanColumns.Any(e => e.Id == id);
        }
    }
}
