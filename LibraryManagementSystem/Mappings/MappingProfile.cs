using AutoMapper;
using LibraryManagementSystem.DTOs.Auth;
using LibraryManagementSystem.DTOs.Authors;
using LibraryManagementSystem.DTOs.BookImages;
using LibraryManagementSystem.DTOs.Books;
using LibraryManagementSystem.DTOs.Borrow;
using LibraryManagementSystem.DTOs.Categories;
using LibraryManagementSystem.DTOs.Notifications;
using LibraryManagementSystem.DTOs.Payments;
using LibraryManagementSystem.DTOs.Publishers;
using LibraryManagementSystem.DTOs.Reservation;
using LibraryManagementSystem.DTOs.Users;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterDto, User>();

            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.RoleName,
                    opt => opt.MapFrom(src => src.Role != null ? src.Role.RoleName : string.Empty));
            CreateMap<UpdateUserDto, User>();

            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();
            CreateMap<Category, CategoryResponseDto>();

            CreateMap<CreateAuthorDto, Author>();
            CreateMap<UpdateAuthorDto, Author>();
            CreateMap<Author, AuthorResponseDto>();

            CreateMap<CreatePublisherDto, Publisher>();
            CreateMap<UpdatePublisherDto, Publisher>();
            CreateMap<Publisher, PublisherResponseDto>();

            CreateMap<CreateBookDto, Book>();
            CreateMap<UpdateBookDto, Book>();



            CreateMap<Book, BookResponseDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.CategoryName : string.Empty))
                .ForMember(dest => dest.PublisherName,
                    opt => opt.MapFrom(src => src.Publisher != null ? src.Publisher.PublisherName : string.Empty))
                .ForMember(dest => dest.AuthorNames,
                    opt => opt.MapFrom(src => src.BookAuthors.Select(ba => ba.Author != null ? ba.Author.AuthorName : string.Empty).ToList()));

            CreateMap<BorrowBookDto, BorrowTransaction>();

            CreateMap<BorrowTransaction, BorrowResponseDto>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Name : string.Empty))
                .ForMember(dest => dest.BookTitle,
                    opt => opt.MapFrom(src => src.Book != null ? src.Book.Title : string.Empty));

            CreateMap<CreateReservationDto, Reservation>();

            CreateMap<Reservation, ReservationResponseDto>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Name : string.Empty))
                .ForMember(dest => dest.BookTitle,
                    opt => opt.MapFrom(src => src.Book != null ? src.Book.Title : string.Empty));

            CreateMap<CreatePaymentDto, Payment>();

            CreateMap<Payment, PaymentResponseDto>();

            CreateMap<AddBookImageDto, BookImage>();
            CreateMap<BookImage, BookImageResponseDto>()
                .ForMember(dest=>dest.BookImageId,
                opt=>opt.MapFrom(src=>src.ImageId));

            CreateMap<Notification, NotificationResponseDto>();
        }
    }
}