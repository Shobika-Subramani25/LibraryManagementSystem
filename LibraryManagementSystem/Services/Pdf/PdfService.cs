using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LibraryManagementSystem.Services.Pdf
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateFineReceiptPdf(
            string userName,
            int transactionId,
            int borrowId,
            decimal amountPaid,
            string paymentMethod,
            DateTime paymentDate)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);
                    page.Size(PageSizes.A4);

                    page.Header()
                        .Text("Library Management System")
                        .FontSize(22)
                        .Bold()
                        .AlignCenter();

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Item().Text("Fine Payment Receipt").FontSize(18).Bold();

                            column.Item().PaddingTop(15).Text($"Receipt No: {transactionId}");
                            column.Item().Text($"User Name: {userName}");
                            column.Item().Text($"Borrow Id: {borrowId}");
                            column.Item().Text($"Amount Paid: Rs. {amountPaid}");
                            column.Item().Text($"Payment Method: {paymentMethod}");
                            column.Item().Text($"Payment Date: {paymentDate}");

                            column.Item().PaddingTop(20)
                                .Text("Payment Status: Paid")
                                .Bold();
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("Thank you for using the Library Management System");
                });
            }).GeneratePdf();
        }
    }
}