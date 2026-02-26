using Microsoft.AspNetCore.Mvc;
using SLMPortalAPI.Models;

namespace SLMPortalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly DataContext _context;

        public ContactController(DataContext context)
        {
            _context = context;
        }

        // GET: api/Contact
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Person>>> GetPersons()
        //{
        //  if (_context.Persons == null)
        //  {
        //      return NotFound();
        //  }
        //    return await _context.Persons.ToListAsync();
        //}

        // GET: api/Contact/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Person>> GetContact(int id)
        {
            if (_context.Persons == null)
            {
                return NotFound();
            }
            var person = await _context.Persons.FindAsync(id);

            if (person == null)
            {
                return NotFound();
            }

            return person;
        }

        // PUT: api/Contact/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(int id, Person person)
        {
            if (id != person.Id)
            {
                return BadRequest();
            }

            _context.Entry(person).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok();
        }

        // POST: api/Contact
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Person>> CreateContact(Person person)
        {
            try
            {
                if (_context.Persons == null)
                {
                    return Problem("Entity set 'DataContext.Persons'  is null.");
                }
                _context.Persons.Add(person);
                await _context.SaveChangesAsync();

                CreatedAtAction("GetContact", new { id = person.Id }, person);
                if (person == null)
                {
                    return StatusCode(500, "Internal server error");
                }
                else
                {
                    return Ok(person);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }

        }

        // DELETE: api/Contact/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            if (_context.Persons == null)
            {
                return NotFound();
            }
            var person = await _context.Persons.FindAsync(id);
            if (person == null)
            {
                return NotFound();
            }

            _context.Persons.Remove(person);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PersonExists(int id)
        {
            return (_context.Persons?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
