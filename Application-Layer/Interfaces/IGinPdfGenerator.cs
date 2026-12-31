 
using Domain_Layer.Models;

namespace Application_Layer.Interfaces
{
    public interface IGinPdfGenerator
    {
        byte[] Generate(GinPrintDto model);
    }

}
