using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SLMPortalAPI.Models;

namespace SLMPortalAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MaintenanceController : ControllerBase
    {
        private const int VC_TID = 8;
        private const int LanguageId = 1033;

        private readonly DataContext _context;
        public MaintenanceController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("{TN}/{showCompleted?}/{showEmpty?}")]
        public async Task<ActionResult<IEnumerable<Local>>> GetLocal(string TN, bool showCompleted=true, bool showEmpty = false)
        {
            int intShowCompleted= (showCompleted) ? 1:0;
            int intShowEmpty = (showEmpty) ? 1 : 0;
            var result = await _context.Locals.FromSqlRaw($"App_Locals '{TN}','',{intShowCompleted},{intShowEmpty}").ToListAsync();
            return Ok(result);
        }

        [HttpGet("{category}")]
        public async Task<ActionResult<IEnumerable<Parameter>>> GetParameter(string category)
        {
            var result = await _context.Parameters.FromSqlRaw($"Parameters_ByCategory '{category}',{LanguageId},{VC_TID}").ToListAsync();
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CC>>> GetBusinessArea()
        {
            //var result = await _context.BAs.FromSqlRaw($"Contracts_GetBUSelection {VC_TID}").ToListAsync();
            var result = await _context.BAs.FromSqlRaw($"Web_Contracts_GetBUSelection {VC_TID}").ToListAsync();
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contractor>>> GetContractors()
        {
            var result = await _context.Contractors.FromSqlRaw($"HRDB_GetContractors {VC_TID}").ToListAsync();
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CC>>> GetCustomers()
        {
            var result = await _context.LEs.FromSqlRaw($"HRDB_LESelection '', 1, {LanguageId},{VC_TID}").ToListAsync();
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LEandBA>>> GetLegalEntityBAs()
        {
            var result = await _context.LEandBAs.FromSqlRaw($"Web_HRDB_GetLEandBA").ToListAsync();
            return Ok(result);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IdValue>>> GetServiceLevels()
        {
            var result = await _context.IdValues.FromSqlRaw($"select [name] as [Value], ID from dbo.SA_Servicelevel where TID in (0,{VC_TID}) order by availability, id").ToListAsync();
            return Ok(result);
        }
    }
}
