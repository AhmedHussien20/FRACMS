using System.Threading.Tasks;
using Application_Layer.Interfaces;
using CMS_API.Models;
using CMS_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class BankController : Controller
    {
        private readonly IDataService _db;
        public ResponseModel responseBody = new ResponseModel();
        public JsonResponse _response = new JsonResponse();

        public BankController(IDataService db)
        {
            _db = db;
        }

        [HttpGet("bank/summary")]
        public async Task<IActionResult> GetBankSummary([FromQuery] string bankCode)
        {
                if (string.IsNullOrEmpty(bankCode))
                {
                    return _response.errorResponse("Bank code is required");
                }
                var reult = await _db.GetBankSummaryAsync(bankCode);
                return _response.getResponse(reult, "Error while fetching bank summary");
        }


        [HttpGet("bank/district")]
        public async Task<IActionResult> GetBankByDistrictId([FromQuery] string districtId)
        {
            if (string.IsNullOrEmpty(districtId))
            {
                return _response.errorResponse("District Id is required");
            }
            var reult = await _db.GetBankByDistrict(districtId);
            return _response.getResponse(reult, "Error while fetching bank summary");
        }
    }
}
