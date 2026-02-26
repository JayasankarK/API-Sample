using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using SLMPortalAPI.Models;

namespace SLMPortalAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CostSplitController : Controller
    {
        private const int LanguageId = 1033;
        private readonly DataContext _context;
        public CostSplitController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("{date}")]
        public async Task<ActionResult<IEnumerable<MARS>>> GetMARSCodes(string date)
        {
            var cdate = "1800-01-01";
            if (IsDate(date))
            {
                cdate = date;
            }
            //var result = await _context.MARSs.FromSqlRaw($"HRDB_GetSubBU 0, '{cdate}', 1,{LanguageId}").ToListAsync();
            //var result = await _context.MARSs.FromSqlRaw($"hrdb.dbo.OLC_GetReportingUnits 0, '{cdate}', 1").ToListAsync();
            var result = await _context.MARSs.FromSqlRaw($"Web_HRDB_GetSubBU 0, '{cdate}', 1").ToListAsync();
            return Ok(result);
        }

        [HttpGet("{IdMARS}")]
        public async Task<ActionResult<MARSRelatedData>> GetMARSRelatedData(int IdMARS)
        {
            var result = await _context.MARSRelatedData.FromSqlRaw($"Contracts_GetMARSRelatedData {IdMARS}").ToListAsync();
            return Ok(result);
        }

        //// GET: api/SLACustomers
        //[HttpGet("{IdSLA}")]
        //public async Task<ActionResult<IEnumerable<SLACustomer>>> GetSlaCustomers(int IdSLA)
        //{
        //    if (_context.SlaCustomers == null)
        //    {
        //        return NotFound();
        //    }
        //    var result = await _context.SlaCustomers.FromSqlRaw($"Contracts_GetCustomerCostSplit {IdSLA}, {LanguageId}").ToListAsync();
        //    if (result == null)
        //    {
        //        return NotFound();
        //    }
        //    else
        //    {
        //        return Ok(result);
        //    }
        //}

        [HttpGet("{typeId}/{MarsCode}/{StartDate}")]
        public async Task<ActionResult<IEnumerable<CostSplit>>> GetPredefinedCostSplits(int typeId,string MarsCode,string StartDate)
        {
            var cdate = "1800-01-01";
            if (IsDate(StartDate))
            {
                cdate = StartDate;
            }

            var result = await _context.CostSplits.FromSqlRaw($"Web_Contracts_GetCustomerCostSplit {typeId}, '{MarsCode}','{cdate}'").ToListAsync();
            if (result == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(result);
            }
        }
        [HttpGet("{SLAId}")]
        public async Task<ActionResult<IEnumerable<FullCostSplit>>> GetCustomerCostSplitsByParentID(int SLAId)
        {
            var result = await _context.FullCostSplits.FromSqlRaw($"Web_Contracts_GetCustomerCostSplitByParentID {SLAId}").ToListAsync();
            if (result == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(result);
            }
        }

        // GET: api/SLACustomers/5
        //[HttpGet("{id}")]
        //public async Task<ActionResult<SLACustomer>> GetCostSplit(int id)
        //{
        //    if (_context.SlaCustomers == null)
        //    {
        //        return NotFound();
        //    }
        //    var sLACustomer = await _context.SlaCustomers.FindAsync(id);

        //    if (sLACustomer == null)
        //    {
        //        return NotFound();
        //    }

        //    return sLACustomer;
        //}

        // PUT: api/SLACustomers/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCostSplit(int id, SLACustomer sLACustomer)
        {
            if (id != sLACustomer.Id)
            {
                return BadRequest();
            }

            _context.Entry(sLACustomer).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CostSplitExists(id))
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

        // POST: api/SLACustomers
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<SLACustomer>> CreateCostSplit(SLACustomer sLACustomer)
        {
            if (_context.SlaCustomers == null)
            {
                return Problem("Entity set 'DataContext.SlaCustomers'  is null.");
            }
            _context.SlaCustomers.Add(sLACustomer);
            await _context.SaveChangesAsync();

            return Ok(sLACustomer);
        }

        // DELETE: api/SLACustomers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCostSplit(int id)
        {
            if (_context.SlaCustomers == null)
            {
                return NotFound();
            }
            var sLACustomer = await _context.SlaCustomers.FindAsync(id);
            if (sLACustomer == null)
            {
                return NotFound();
            }

            _context.SlaCustomers.Remove(sLACustomer);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CostSplitExists(int id)
        {
            return (_context.SlaCustomers?.Any(e => e.Id == id)).GetValueOrDefault();
        }

        public static bool IsDate(string tempDate)
        {
            DateTime fromDateValue;
            var formats = new[] {"yyyy-MM-dd" };
            if (DateTime.TryParseExact(tempDate, formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out fromDateValue))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
