using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SLMPortalAPI.Models;
using System;
using System.Security.Cryptography;

namespace SLMPortalAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SLAController : ControllerBase
    {
        private const int VC_TID = 8;
        private const int LanguageId = 1033;
        private const int DefaultSecurityGroup = 1;
        private readonly DataContext _context;
        private readonly IConfiguration _configuration;
        public SLAController(DataContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SLAType>>> GetSLATypes()
        {
            var result = await _context.SLATypes.FromSqlRaw($"Contracts_GetCreationTypes {VC_TID},'',1,'',{LanguageId}").ToListAsync();
            return Ok(result);
        }

        [HttpGet("{typeId}/{tid?}")]
        public async Task<ActionResult<SLANumber>> GetNewNumber(int typeId, int tid = VC_TID)
        {
            var num = await _context.SLANumbers.FromSqlRaw($"Contracts_GetNewNumber {typeId},{tid}").ToListAsync();
            return Ok(num);
        }

        // GET: api/SLAs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SLA>> GetSLA(int id)
        {
            if (_context.SLAs == null)
            {
                return NotFound();
            }
            var sla = await _context.SLAs.FindAsync(id);

            if (sla == null)
            {
                return NotFound();
            }

            return Ok(sla);
        }

        [HttpPost]
        public async Task<ActionResult<CreatedSLA>> CreateSLA(SLACreate slaCreate)
        {
            int typeId = slaCreate.typeId;
            string num = slaCreate.SLANumber;
            int le = slaCreate.LE_Id;
            int sg = DefaultSecurityGroup;
            string description = slaCreate.description;
            string version = slaCreate.version;
            string date = "";
            string childNum = "1";
            int user = _configuration.GetValue<int>("App:APIUserId");//slaCreate.user;
            int tid = VC_TID;
            int cid = slaCreate.contractorId;
            int lid = LanguageId;

            var result = await _context.CreatedSLAs.FromSqlRaw($"Contracts_CreateContract {typeId},'{num}',{le},{sg},'{description}','{version}','{date}','{childNum}',{user},{tid},{cid},{lid}").ToListAsync();
            return Ok(result);
        }

        // PUT: api/SLAs/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSLA(int id, SLA sla)
        {
            if (id != sla.Id)
            {
                return BadRequest();
            }

            _context.Entry(sla).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SLAExists(id))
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

        // DELETE: api/SLAs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSLA(int id)
        {
            int APIUserId = _configuration.GetValue<int>("App:APIUserId");
            if (_context.SLAs == null)
            {
                return NotFound();
            }
            if (!SLAExists(id))
            {
                return NotFound();
            }
            var sla = await _context.SLAs.FindAsync(id);
            if (sla == null)
            {
                return NotFound();
            }

            var result = await Task.Run(() => _context.Database.ExecuteSqlInterpolatedAsync($"Contracts_RemoveContract {id},{APIUserId}"));

            return Ok(result);
        }
        [HttpPut("{parentId}/{StartDate}")]
        public async Task<IActionResult> UpdateStartDate(int parentId, string StartDate)
        {
            DateTime startDate;
            startDate = ParseDate(StartDate);
            DateTime defaultStartDate = new DateTime(1900, 1, 1, 0, 0, 0);
            DateTime defaultEndDate = new DateTime(9999, 12, 31, 11, 59, 59);
            if (startDate.ToLongDateString() == null)
            {
                return BadRequest();
            }
            else if (DateTime.Compare(startDate, defaultStartDate) < 1 || DateTime.Compare(startDate, defaultEndDate) > 1)
            {
                return BadRequest();
            }
            if (!SLAExists(parentId))
            {
                return NotFound();
            }
            string sql = "EXEC SLA_UpdateStartDate @ID_SLA, @Start_Date, @LID";

            List<SqlParameter> parms = new List<SqlParameter>
            { 
                // Create parameters    
                new SqlParameter { ParameterName = "@ID_SLA", Value = parentId },
                new SqlParameter { ParameterName = "@Start_Date", Value = startDate },
                new SqlParameter { ParameterName = "@LID", Value = LanguageId }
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

        [HttpGet("{parentId}/{tid?}")]
        public async Task<ActionResult<IEnumerable<CreatedSLA>>> GetChildSLAs(int parentId, int tid = VC_TID)
        {
            var result = await _context.CreatedSLAs.FromSqlRaw($"Contracts_GetChilds {parentId},{tid}").ToListAsync();
            return Ok(result);
        }

        [HttpGet("{typeId}/{slaNumber}")]
        public async Task<IActionResult> IsSLAExisting(int typeId, string slaNumber)
        {
            var result = await _context.SLAs.FromSqlRaw($"Web_SLA_IsExistingByNumber {typeId},'{slaNumber}'").ToListAsync();
            if (result.Count > 0)
            {
                return Ok(true);
            }
            else
            {
                return Ok(false);
            }
        }
        [HttpPut("{SLAId}")]
        public async Task<IActionResult> UpdateSLAFunction(int SLAId, SLAFunction FN)
        {
            string APIUser= _configuration.GetValue<string>("App:APIUser");
            if (SLAId != FN.IdTable)
            {
                return BadRequest();
            }
            if (!SLAExists(SLAId))
            {
                return NotFound();
            }
            string sql = "EXEC Web_Contracts_CreateFunction @SLAID, @Description, @Dependencies, @Exceptions, @ChUser";

            List<SqlParameter> parms = new List<SqlParameter>
            { 
                // Create parameters    
                new SqlParameter { ParameterName = "@SLAID", Value = SLAId },
                new SqlParameter { ParameterName = "@Description", Value = FN.Description },
                new SqlParameter { ParameterName = "@Dependencies", Value = FN.Dependencies },
                new SqlParameter { ParameterName = "@Exceptions", Value = FN.Exceptions },
                new SqlParameter { ParameterName = "@ChUser", Value = APIUser },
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
        public async Task<IActionResult> UpdateSLAProperties(int SLAId, SLAProperties SP)
        {
            if (SLAId != SP.Id)
            {
                return BadRequest();
            }
            if (!SLAExists(SLAId))
            {
                return NotFound();
            }
            string sql = string.Format("Update dbo.SLA_Properties set [CountryFocus] = '{0}' where id= {1}", SP.CountryFocus, SLAId);

            var result = await _context.Database.ExecuteSqlRawAsync(sql);
            if (result > 0)
            {
                return Ok();
            }
            else
            {
                return NotFound();
            }
        }
        [HttpGet("{tid?}")]
        public async Task<ActionResult<IEnumerable<SLAShort>>> GetActiveSLANumbers(int tid = VC_TID)
        {
            var result = await _context.SLAShorts.FromSqlRaw($"Web_GetActiveSLAToTransfer {tid}").ToListAsync();
            return Ok(result);
        }
        [HttpGet("{tid?}/{typeId?}")]
        public async Task<ActionResult<IEnumerable<IdValue>>> GetActiveSLANames(int tid = VC_TID, int typeId = 0)
        {
            var result = await _context.IdValues.FromSqlRaw($"Web_SLA_ExistingNames {tid},{typeId}").ToListAsync();
            return Ok(result);
        }
        private bool SLAExists(int id)
        {
            return (_context.SLAs?.Any(e => e.Id == id)).GetValueOrDefault();
        }
        [HttpGet("{SLAId}")]
        public async Task<ActionResult<IEnumerable<SLATemplate>>> GetSLATemplateData(int SLAId)
        {
            var result = await _context.SLATemplates.FromSqlRaw($"Web_GetContractTemplateValues {SLAId}").ToListAsync();
            return Ok(result);
        }

        private DateTime ParseDate(string dateIn)
        {
            DateTime dateOut;
            bool isSuccess = DateTime.TryParse(dateIn, out dateOut);
            return (dateOut);
        }
    }
}
