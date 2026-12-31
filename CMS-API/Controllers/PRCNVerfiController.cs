using System.Threading.Tasks;
using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class PRCNVerfiController : Controller
    {
        private readonly IDataService _db;
        public ResponseModel responseBody = new ResponseModel();
        public JsonResponse _response = new JsonResponse();

        public PRCNVerfiController(IDataService db)
        {
            _db = db;
        }

        [HttpGet("bcl/list")]
        public async Task<IActionResult> GetPRCNVerifiSummary([FromQuery] string type, [FromQuery] string code)
        {
            if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(code))
                return BadRequest("Type and code are required.");

            var reult = await _db.GetBclListingCombinedAsync(type, code);
            return _response.getResponse(reult, "Error while fetching bank summary");
        }


       
    }
}
