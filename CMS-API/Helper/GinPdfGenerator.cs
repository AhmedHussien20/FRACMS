using Application_Layer.Interfaces;
using Domain_Layer.Models;
using QuestPDF.Fluent;

namespace CMS_API.Helper
{
    public class GinPdfGenerator : IGinPdfGenerator
    {
        public byte[] Generate(GinPrintDto model)
        {
            var doc = new GinPdfDocument(model);
            return doc.GeneratePdf();
        }

    }



}
