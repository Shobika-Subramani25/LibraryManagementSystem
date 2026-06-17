using LibraryManagementSystem.DTOs.Borrow;
using LibraryManagementSystem.DTOs.Notifications;

namespace LibraryManagementSystem.Services.Borrow
{
    public interface IBorrowService
    {
        Task<BorrowResponseDto> BorrowBookAsync(BorrowBookDto borrowBookDto);

        Task<BorrowResponseDto> ReturnBookAsync(int borrowId);

        Task<List<BorrowResponseDto>> GetAllBorrowTransactionsAsync();

        Task<BorrowResponseDto> GetBorrowTransactionByIdAsync(int borrowId);

        Task<List<BorrowResponseDto>> GetBorrowTransactionsByUserIdAsync(int userId);

        Task<BorrowResponseDto> MarkBookAsLostAsync(int borrowId);

        Task<bool> SendReturnRequestAsync(ReturnRequestDto returnRequestDto);


    }
}