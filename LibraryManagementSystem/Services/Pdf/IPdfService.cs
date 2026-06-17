namespace LibraryManagementSystem.Services.Pdf
{
    public interface IPdfService
    {
        byte[] GenerateFineReceiptPdf(
            string userName,
            int transactionId,
            int borrowId,
            decimal amountPaid,
            string paymentMethod,
            DateTime paymentDate);
    }
}