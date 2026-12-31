using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Models
{
    public class GinLineItemDto
    {
        public string ItemNum { get; set; }
        public string ItemDescr { get; set; }

        public double Quantity { get; set; }
        public double UnitPrice { get; set; }
        public string UnitType { get; set; }

        public double LineTotal { get; set; }
        public double LineVat { get; set; }
        public string DeliveryLocation { get; set; }
        public double SQtyOrdered { get; set; }
        public double DQtyBO { get; set; }

        public int? LAdditionalNumber01 { get; set; }

        public double? RetractedQuantity { get; set; }
        public double? RetractedLineTotal { get; set; }
        public double? RetractedLAdditionalNumber01 { get; set; }

        public string GinBagType { get; set; }
    }
    public class GinHeaderDto
    {
        public int OrderID { get; set; }
        public int OrderType { get; set; }

        public string CustomerID { get; set; }
        public string STranNo { get; set; }
        public string SLinkedTranNo { get; set; }

        public DateTime? EntryDate { get; set; }
        public string PurchaseOrderNumber { get; set; }

        // Shipping = Customer
        public string ShipName { get; set; }

        // Logistics
        public string SIDNo { get; set; }
        public string STransporter { get; set; }
        public string SVehicleNumber { get; set; }
        public string Depot { get; set; }
        public string SLocationID { get; set; }
        public string STerminal { get; set; }

        // GIN Info
        public int? GINType { get; set; }
        public string GINTransactionType { get; set; }
        public string GINStatus { get; set; }
        public string GINModifyBy { get; set; }
        public DateTime? GINModifyDate { get; set; }
        public string GINWeightSource { get; set; }
        public DateTime? Timestamp { get; set; }

        // ✅ NEW
        public string Remarks { get; set; }
    }

    public class GinPrintDto
    {
        public GinHeaderDto Header { get; set; }
        public List<GinLineItemDto> Items { get; set; } 
    }
    public class GinRawRowDto
    {
        // Header
        public int OrderID { get; set; }
        public int OrderType { get; set; }
        public string CustomerID { get; set; }
        public string STranNo { get; set; }
        public string SLinkedTranNo { get; set; }
        public DateTime? EntryDate { get; set; }
        public string PurchaseOrderNumber { get; set; }

        public double? DCustOpenBalance { get; set; }

        public string ShipName { get; set; }
        public string ShipAddress { get; set; }
        public string ShipCity { get; set; }
        public string ShipStateOrProvince { get; set; }
        public string ShipCountry { get; set; }
        public string ShipPhoneNumber { get; set; }
        public string ShipContact { get; set; }
        public string SShipEmail { get; set; }

        public string SBillAddr { get; set; }
        public string SBillCity { get; set; }
        public string SBillProvince { get; set; }
        public string SBillCountry { get; set; }
        public string SBillPhoneNo { get; set; }
        public string SBillEmail { get; set; }
        public string SBillContact { get; set; }

        public string SIDNo { get; set; }
        public string STransporter { get; set; }
        public string SVehicleNumber { get; set; }
        public string Depot { get; set; }

        public string SLocationID { get; set; }
        public string STerminal { get; set; }

        

        public int? GINType { get; set; }
        public string GINTransactionType { get; set; }
        public string GINStatus { get; set; }

        public string GINModifyBy { get; set; }
        public DateTime? GINModifyDate { get; set; }

        public string GINWeightSource { get; set; }
        public DateTime? Timestamp { get; set; }

        public string Remarks { get; set; }

        // Line
        public string ItemNum { get; set; }
        public string ItemDescr { get; set; }
        public double Quantity { get; set; }
        public double UnitPrice { get; set; }
        public string UnitType { get; set; }
        public double LineTotal { get; set; }
        public double LineVat { get; set; }
        public double SQtyOrdered { get; set; }
        public double DQtyBO { get; set; }
        public int? LAdditionalNumber01 { get; set; }

        public double? RetractedQuantity { get; set; }
        public double? RetractedLineTotal { get; set; }
        public double? RetractedLAdditionalNumber01 { get; set; }

        public string GinBagType { get; set; }
    }


}
