using Asp.Versioning;
using LibraryManagementSystem.DTOs.Borrow;
using LibraryManagementSystem.DTOs.Notifications;
using LibraryManagementSystem.Services.Borrow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    public class BorrowController : ControllerBase
    {
        private readonly IBorrowService _borrowService;

        public BorrowController(IBorrowService borrowService)
        {
            _borrowService = borrowService;
        }

        [HttpPost("borrow")]
        public async Task<IActionResult> BorrowBook(BorrowBookDto borrowBookDto)
        {
            var loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            if (role != "Admin" && loggedInUserId != borrowBookDto.UserId)
            {
                return Forbid();
            }

            return Ok(await _borrowService.BorrowBookAsync(borrowBookDto));
        }

        [HttpPut("return/{borrowId}")]
        public async Task<IActionResult> ReturnBook(int borrowId)
        {
            var borrow = await _borrowService.GetBorrowTransactionByIdAsync(borrowId);

            var loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            if (role != "Admin" && loggedInUserId != borrow.UserId)
            {
                return Forbid();
            }

            return Ok(await _borrowService.ReturnBookAsync(borrowId));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllBorrowTransactions()
        {
            return Ok(await _borrowService.GetAllBorrowTransactionsAsync());
        }

        [HttpGet("{borrowId}")]
        public async Task<IActionResult> GetBorrowTransactionById(int borrowId)
        {
            var borrow = await _borrowService.GetBorrowTransactionByIdAsync(borrowId);

            var loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            if (role != "Admin" && loggedInUserId != borrow.UserId)
            {
                return Forbid();
            }

            return Ok(borrow);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetBorrowTransactionsByUserId(int userId)
        {
            var loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            if (role != "Admin" && loggedInUserId != userId)
            {
                return Forbid();
            }

            return Ok(await _borrowService.GetBorrowTransactionsByUserIdAsync(userId));
        }

        [HttpPut("lost/{borrowId}")]
        public async Task<IActionResult> MarkBookAsLost(int borrowId)
        {
            var borrow = await _borrowService.GetBorrowTransactionByIdAsync(borrowId);

            var loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            if (role != "Admin" && loggedInUserId != borrow.UserId)
            {
                return Forbid();
            }

            return Ok(await _borrowService.MarkBookAsLostAsync(borrowId));
        }

        [HttpPost("return-request")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SendReturnRequest(ReturnRequestDto returnRequestDto)
        {
            var result = await _borrowService.SendReturnRequestAsync(returnRequestDto);

            return Ok(new
            {
                message = "Return request sent successfully",
                success = result
            });
        }
    }
}