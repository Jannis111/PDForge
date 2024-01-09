namespace PDForgeAPI.Examples;
using PDForgeAPI.Utility;

public class InvoiceExample
{
    public void GenerateInvoice()
{
    PDForge.Create()
        .SetDocumentName("Commercial Invoice")
        .SetMargins(2, Unit.CM)
        .AddPage(page =>
        {
            page.AddHeader(header =>
            {
                header.SetMargins(0.5f, Unit.CM)
                    .AddText("Covadis Klant", text =>
                    {
                        text.SetFont(Fonts.Arial)
                            .SetAlignment(Alignment.Left)
                            .SetTextSize(16)
                            .SetBold()
                            .SetUnderline();
                    });
            });

            page.AddBody(body =>
            {
                body.AddText("Bill To:", text =>
                {
                    text.SetFont(Fonts.Arial)
                        .SetTextSize(12)
                        .SetBold()
                        ;
                });

                body.AddText("Company Name", text =>
                {
                    text.SetFont(Fonts.Arial)
                        .SetTextSize(12)
                        ;
                });

                body.AddText("Address Line 1", text =>
                {
                    text.SetFont(Fonts.Arial)
                        .SetTextSize(12)
                        ;
                });

                body.AddText("City, Country", text =>
                {
                    text.SetFont(Fonts.Arial)
                        .SetTextSize(12)
                        ;
                });

                body.AddText("Invoice Date: January 8, 2024", text =>
                {
                    text.SetFont(Fonts.Arial)
                        .SetTextSize(12)
                        .SetBold()
                        ;
                });

                body.AddTable(table =>
                {
                    table.Row(row =>
                    {
                        row.Column(column =>
                        {
                            column.AddText("Product Name", text =>
                            {
                                text.SetFont(Fonts.Arial)
                                    .SetAlignment(Alignment.Left)
                                    .SetTextSize(12)
                                    .SetBold()
                                    ;
                            });
                        });

                        row.Column(column =>
                        {
                            column.AddText("Quantity", text =>
                            {
                                text.SetFont(Fonts.Arial)
                                    .SetAlignment(Alignment.Center)
                                    .SetTextSize(12)
                                    .SetBold()
                                    ;
                            });
                        });

                        row.Column(column =>
                        {
                            column.AddText("Unit Price", text =>
                            {
                                text.SetFont(Fonts.Arial)
                                    .SetAlignment(Alignment.Center)
                                    .SetTextSize(12)
                                    .SetBold()
                                    ;
                            });
                        });

                        row.Column(column =>
                        {
                            column.AddText("Total", text =>
                            {
                                text.SetFont(Fonts.Arial)
                                    .SetAlignment(Alignment.Center)
                                    .SetTextSize(12)
                                    .SetBold()
                                    ;
                            });
                        });
                    });

                    // Add your actual product/service data here
                    table.Row(row =>
                    {
                        row.Column(column =>
                        {
                            column.AddText("Product 1", text =>
                            {
                                text.SetFont(Fonts.Arial)
                                    .SetAlignment(Alignment.Left)
                                    .SetTextSize(12)
                                    ;
                            });
                        });

                        row.Column(column =>
                        {
                            column.AddText("2", text =>
                            {
                                text.SetFont(Fonts.Arial)
                                    .SetAlignment(Alignment.Center)
                                    .SetTextSize(12)
                                    ;
                            });
                        });

                        row.Column(column =>
                        {
                            column.AddText("$50.00", text =>
                            {
                                text.SetFont(Fonts.Arial)
                                    .SetAlignment(Alignment.Center)
                                    .SetTextSize(12)
                                    ;
                            });
                        });

                        row.Column(column =>
                        {
                            column.AddText("$100.00", text =>
                            {
                                text.SetFont(Fonts.Arial)
                                    .SetAlignment(Alignment.Center)
                                    .SetTextSize(12);
                            });
                                });
                    });

                    // Add more rows for additional products/services
                });

                body.AddText("Total Amount: $1000.00", text =>
                {
                    text.SetFont(Fonts.Arial)
                        .SetAlignment(Alignment.Right)
                        .SetTextSize(12)
                        .SetBold();

                });
            });
        })
        .SaveToFilePath("");
}

}