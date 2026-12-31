using System.Threading.Tasks;
using Application_Layer.Interfaces;
using CMS_API.Helper;
using CMS_API.Models;
using CMS_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;

namespace CMS_API.Controllers
{
    [AllowAnonymous]
    public class ReportController : Controller
    {
        private readonly IDataService _db;
        public ResponseModel responseBody = new ResponseModel();
        public JsonResponse _response = new JsonResponse();

        public ReportController(IDataService db)
        {
            _db = db;
        }


        [HttpGet("export")]
        public async Task<IActionResult> ExportGin(string ginNumber)
        {
            if (string.IsNullOrWhiteSpace(ginNumber))
                return BadRequest("GIN number is required");

            var data = await _db.GetGinForPrintAsync(ginNumber);

            if (data == null)
                return NotFound("GIN not found");

            // Generate PDF
            var doc = new GinPdfDocument(data);
            byte[] pdfBytes = doc.GeneratePdf();

            // Return File
            return File(
                pdfBytes,
                "application/pdf",
                $"GIN_{ginNumber}.pdf"
            );
        }



    }
}
