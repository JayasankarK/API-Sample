using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SLMPortalAPI.Models;

namespace SLMPortalAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PropertyController : Controller
    {
        private readonly DataContext _context;
        public PropertyController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("{SLAId}")]
        public async Task<ActionResult<IEnumerable<ObjectProperty>>> GetObjectPropertyList(int SLAId)
        {
            var result = await _context.ObjectProperties.FromSqlRaw($"Web_Contracts_GetObjectPropertyList {SLAId}").ToListAsync();
            if (result[0].Id >0) 
            {
                return Ok(result);
            }
            else 
            { 
                return NotFound(); 
            }
            
        }
        [HttpGet("{SLAId}")]
        public async Task<ActionResult<IEnumerable<ObjectPropertyValue>>> GetObjectPropertyValueList(int SLAId)
        {
            var result = await _context.ObjectPropertyValues.FromSqlRaw($"Web_Contracts_GetObjectPropertyValueList {SLAId}").ToListAsync();
            if (result[0].Id > 0)
            {
                return Ok(result);
            }
            else
            {
                return NotFound();
            }

        }

        [HttpGet("{typeId}")]
        public async Task<ActionResult<IEnumerable<ObjectProperty>>> GetObjectPropertyListByTypeId(int typeId)
        {
            var result = await _context.ObjectProperties.FromSqlRaw($"Web_Contracts_GetObjectPropertyListById {typeId}").ToListAsync();
            if (result[0].Id > 0)
            {
                return Ok(result);
            }
            else
            {
                return NotFound();
            }

        }

        [HttpPut("{SLAId}")]
        public async Task<IActionResult> UpdateObjectProperty(int SLAId, PropertyValue PV)
        {
            if (!SLAExists(SLAId))
            {
                return NotFound();
            }
            string sql = "EXEC Contracts_SetAddProperty @ID, @Property, @Value";

            List<SqlParameter> parms = new List<SqlParameter>
            { 
                // Create parameters    
                new SqlParameter { ParameterName = "@ID", Value = SLAId },
                new SqlParameter { ParameterName = "@Property", Value = PV.Property },
                new SqlParameter { ParameterName = "@Value", Value = PV.Value }
            };
            var result = await _context.Database.ExecuteSqlRawAsync(sql, parms.ToArray());
            if (result > 0)
            {
                return Ok();
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("{SLAId}")]
        public async Task<IActionResult> UpdateITServiceContinuity(int SLAId, ITSC iTSC)
        {
            if (!SLAExists(SLAId))
            {
                return NotFound();
            }
            if (SLAId != iTSC.ID)
            {
                return BadRequest();
            }

            string sql = "EXEC Web_Contracts_SetRecoveryTime @SLAID, @RTO, @RPO, @RTO_Measure, @RPO_Measure, @LastPerContTest, @LastUpdatITContPlan";

            DateTime LPCT= (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue;
            DateTime LUITCP = (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue;
            if (iTSC != null) { 
                if (iTSC.LastUpdateOfITContinuityPlan != null)
                {
                    LUITCP = GetValidSQLDateRange((DateTime)iTSC.LastUpdateOfITContinuityPlan);
                }
                if (iTSC.LastPerformedContinuityTest != null)
                {
                    LPCT = GetValidSQLDateRange((DateTime)iTSC.LastPerformedContinuityTest);
                }
            }


            List<SqlParameter> parms = new List<SqlParameter>
            { 
                // Create parameters    
                new SqlParameter { ParameterName = "@SLAID", Value = SLAId },
                new SqlParameter { ParameterName = "@RTO", Value = iTSC.RTO },
                new SqlParameter { ParameterName = "@RPO", Value = iTSC.RPO },
                new SqlParameter { ParameterName = "@RTO_Measure", Value = iTSC.RTO_Measure },
                new SqlParameter { ParameterName = "@RPO_Measure", Value = iTSC.RPO_Measure },
                new SqlParameter { ParameterName = "@LastPerContTest", Value = LPCT },
                new SqlParameter { ParameterName = "@LastUpdatITContPlan", Value = LUITCP}
            };
            var result = await _context.Database.ExecuteSqlRawAsync(sql, parms.ToArray());
            if (result > 0)
            {
                return Ok();
            }
            else
            {
                return NotFound();
            }
        }

        private bool SLAExists(int id)
        {
            return (_context.SLAs?.Any(e => e.Id == id)).GetValueOrDefault();
        }

        private DateTime GetValidSQLDateRange(DateTime date)
        {
            DateTime rngMin = (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue;
            DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

            if (date >= rngMin && date < rngMax)
            {
                return date;
            }
            else
            {
                return rngMin;
            }
        }
            
    }
}
