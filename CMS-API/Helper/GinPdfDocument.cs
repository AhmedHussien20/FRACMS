using Domain_Layer.Models;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;
using QuestPDF.Fluent;
using System.IO;
using System;

namespace CMS_API.Helper
{
    public class GinPdfDocument : IDocument
    {
        private readonly GinPrintDto _model;
        private readonly byte[] _logo;

        public GinPdfDocument(GinPrintDto model)
        {
            _model = model;
            var logoPath = Path.Combine(AppContext.BaseDirectory, "Assets", "logo.png");
            _logo = File.Exists(logoPath) ? File.ReadAllBytes(logoPath) : null;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        // ✅ REQUIRED by interface
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Content().Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Element(ComposeHeader);
                    col.Item().Element(ComposeItemsTable);
                    col.Item().Element(ComposeRemarksSection);
                    col.Item().Element(ComposeFooter);


                });
            });
        }


        void ComposeHeader(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().Row(row =>
                {
                    // ===== LEFT: Logo + Agency =====
                    row.ConstantItem(220).Column(left =>
                    {
                        if (_logo != null)
                        {
                            left.Item()
                                .Height(60)
                                .AlignLeft()
                                .Image(_logo, ImageScaling.FitArea);
                        }

                        left.Item().PaddingTop(5).Text("FOOD RESERVE AGENCY").Bold().FontSize(11);

                        left.Item().Text("Securing National Food Reserve & Taking Wealth to Rural Zambia")
                            .FontSize(8);
                    });

                    // ===== CENTER: Document Title =====
                    row.RelativeItem()
                        .AlignCenter()
                        .PaddingTop(10)    
                        .Column(col =>
                        {
                            col.Item()
                                .AlignCenter()
                                .Text("GOODS ISSUE NOTE")
                                .Bold()
                                .FontSize(16);

                            col.Item()
                                .AlignCenter()
                                .Text("(GIN)")
                                .SemiBold()
                                .FontSize(12);
                        });

                    // ===== RIGHT: GIN / Customer / Date =====
                    row.ConstantItem(220).Column(right =>
                    {
                        right.Item().AlignRight().Text($"Date: {_model.Header.EntryDate:dd-MM-yyyy}");

                        right.Item().PaddingTop(5).AlignRight().Text($"GIN No: {_model.Header.STranNo}").Bold();

                        right.Item().PaddingTop(3).AlignRight().Text($"Customer ID: {_model.Header.CustomerID}");

                        right.Item().AlignRight().Text($"{_model.Header.ShipName}");
                    });
                });

                col.Item().PaddingTop(5).LineHorizontal(1);
            });
        }







        void ComposeOrderInfo(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.RelativeColumn();
                    c.RelativeColumn();
                    c.RelativeColumn();
                    c.RelativeColumn();
                });

                table.Cell().Text("Account No").Bold();
                table.Cell().Text("Salesperson").Bold();
                table.Cell().Text("Our Reference").Bold();
                table.Cell().Text("Valid Until").Bold();

                table.Cell().Text(_model.Header.CustomerID);
                //able.Cell().Text(_model.Header.SBillContact);
                table.Cell().Text(_model.Header.SLinkedTranNo);
                table.Cell().Text(_model.Header.EntryDate.ToString());
            });
        }
        void ComposeRemarksSection(IContainer container)
        {
            container.PaddingTop(6).Column(col =>
            {
                col.Item().Text("Remarks").SemiBold().FontSize(9);

                col.Item()
                    .Border(1)
                    .BorderColor(Colors.Grey.Lighten2)
                    .Padding(4)
                    .MinHeight(25)                
                    .DefaultTextStyle(x => x.FontSize(8))  
                    .Text(string.IsNullOrWhiteSpace(_model.Header.Remarks)
                        ? "-"
                        : _model.Header.Remarks);
            });
        }


        //void ComposeBody(IContainer container)
        //{
        //    container.Column(col =>
        //    {
        //        col.Item().PaddingVertical(5).Row(row =>
        //        {
        //            row.RelativeItem().Text($"Account No: {_model.Header.CustomerID}");
        //            row.RelativeItem().Text($"Salesperson: {_model.Header.DOPreparedBy}");
        //            row.RelativeItem().Text($"Our Reference: {_model.Header.PurchaseOrderNumber}");
        //            row.RelativeItem().Text($"Valid Until: {_model.Header.EntryDate:yyyy-MM-dd}");
        //        });

        //        col.Item().PaddingTop(10).Element(ComposeItemsTable);
        //    });
        //}
        void ComposeItemsTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2); // Delivery Order No
                    columns.RelativeColumn(4); // Description
                    columns.RelativeColumn(3); // Issuing Depot Location
                    columns.RelativeColumn(2); // MT Issued
                    columns.RelativeColumn(2); // Bags Issued
                    columns.RelativeColumn(2); // Unit Price
                    columns.RelativeColumn(2); // Total
                });

                // ===== Header =====
                table.Header(header =>
                {
                    header.Cell().Element(HeaderCellStyle).Text("Delivery Order No.");
                    header.Cell().Element(HeaderCellStyle).Text("Description");
                    header.Cell().Element(HeaderCellStyle).Text("Issuing Depot Location");
                    header.Cell().Element(HeaderCellStyle).Text("MT Issued");
                    header.Cell().Element(HeaderCellStyle).Text("Bags Issued");
                    header.Cell().Element(HeaderCellStyle).Text("Unit Price");
                    header.Cell().Element(HeaderCellStyle).Text("Total");
                });

                // ===== Rows =====
                foreach (var item in _model.Items)
                {
                    table.Cell().Element(BodyCellStyle).Text(_model.Header.SLinkedTranNo ?? "-"); // Delivery Order
                    table.Cell().Element(BodyCellStyle).Text(item.ItemDescr ?? "-");
                    table.Cell().Element(BodyCellStyle).Text(_model.Header.Depot ?? _model.Header.SLocationID ?? "-");
                    table.Cell().Element(BodyCellStyle).Text(item.Quantity.ToString("0.###")); // MT Issued
                    table.Cell().Element(BodyCellStyle).Text(item.LAdditionalNumber01?.ToString() ?? "-"); // Bags Issued
                    table.Cell().Element(BodyCellStyle).Text(item.UnitPrice.ToString("N2"));
                    table.Cell().Element(BodyCellStyle).Text(item.LineTotal.ToString("N2"));
                }
            });
        }


       void ComposeFooter(IContainer container)
{
    container.PaddingTop(10).Column(col =>
    {
        col.Item().LineHorizontal(1);

        col.Item().PaddingTop(6).Column(inner =>
        {
            // ===== Row 1 =====
            inner.Item().Row(row =>
            {
                row.RelativeItem().Text($"Prepared by: {_model.Header.GINModifyBy ?? "________"}").FontSize(8);

                row.RelativeItem().Text("Approved by: ____________________").FontSize(8);

                row.RelativeItem().Text($"Transporter: {_model.Header.STransporter ?? "________"}").FontSize(8);

                row.RelativeItem().Text($"Received by: {_model.Header.ShipName ?? "________"}").FontSize(8);
            });

            // ===== Row 2 =====
            inner.Item().PaddingTop(3).Row(row =>
            {
                row.RelativeItem().Text("Signature: ____________________").FontSize(8);

                row.RelativeItem().Text("Signature: ____________________").FontSize(8);

                row.RelativeItem().Column(c =>
                {
                    c.Item().Text($"Vehicle No: {_model.Header.SVehicleNumber ?? "________"}").FontSize(8);
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().Text($"Identity: {_model.Header.SIDNo ?? "________"}").FontSize(8);
                    c.Item().Text("Signature: ____________________").FontSize(8);
                });
            });
        });
    });
}



        IContainer HeaderCellStyle(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Background(Colors.Grey.Lighten4)
                .Padding(3)
                .DefaultTextStyle(x => x.SemiBold().FontSize(9));
        }

        IContainer BodyCellStyle(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(3)
                .DefaultTextStyle(x => x.FontSize(9));
        }




    }
}

