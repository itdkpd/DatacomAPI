using Datacom.Models;
using Datacom.Services;
using Microsoft.AspNetCore.Mvc;

namespace Datacom.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DatacomController : ControllerBase
    {
        private readonly DatacomService _datacomService;

        public DatacomController(DatacomService datacomService)
        {
            _datacomService = datacomService;
        }

        [HttpGet]
        public async Task<ServiceResponse<DemographicDetails>> GetAsync(string name)
        {
            return await _datacomService.GetDetails(name);
        }
    }
}
