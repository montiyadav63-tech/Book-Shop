using AutoMapper;
using NetTopologySuite.Algorithm;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnologyKeeda.BookShop.API.DTOs;
using TechnologyKeeda.BookShop.API.Entities;

namespace TechnologyKeeda.BookShop.API.Mappers
{
    public class BookshopMapper :  Profile
    {
        public BookshopMapper(GeometryFactory geometry) {
            CreateMap<Category, CategoryDTO>();
            CreateMap<CategoryCreationDTO, Category>();
            CreateMap<Author, AuthorDto>();
            CreateMap<AuthorCreationDto, Author>()
               .ForMember(dest=>dest.Picture,opt=>opt.Ignore());


            CreateMap<Book, BookDTO>()
                .ForMember(dest => dest.Categories, opt => opt.MapFrom(MapToCategoryDTO))
                .ForMember(dest=>dest.Authors,opt=>opt.MapFrom(MapToAuthroDTO))
                .ForMember(dest=>dest.Shops,opt=>opt.MapFrom(MapToShopDTO));

            CreateMap<BookCreationDTO, Book>()
                .ForMember(dest => dest.BookCategories, opt => opt.MapFrom(MaptoBookCategories))
                .ForMember(dest => dest.BookAuthors, opt => opt.MapFrom(MaptoBookAuthor))
                .ForMember(dest=>dest.BooksShops, opt=>opt.MapFrom(MaptoBookShop));

            CreateMap<BookShopCreationDTO, Shop>()
                .ForMember(dest => dest.Loation, opt => opt.MapFrom(dto => geometry.CreatePoint(new Coordinate(dto.Longitude, dto.Latitude))));

            CreateMap<Shop, BookShopDTO>()
                .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => src.Loation.Y))
                .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => src.Loation.X));



        }

        private List<BooksShop> MaptoBookShop(BookCreationDTO dTO,Book book)
        {
            List<BooksShop> dtoList = new List<BooksShop>();

            if (dTO.ShopIds == null) { return  dtoList; }
            
                foreach (var item in dTO.ShopIds)
                {
                    dtoList.Add(new BooksShop
                    {
                        ShopId=item
                       

                    });

                
                }

            return dtoList;
        }

        private List<BookAuthor> MaptoBookAuthor(BookCreationDTO dTO, Book book)
        {
            List<BookAuthor> dtoList = new List<BookAuthor>();

            if (dTO.AuthorIds == null) { return dtoList; }

            foreach (var item in dTO.AuthorIds)
            {
                dtoList.Add(new BookAuthor
                {
                    AuthorId = item
                });
            }

            return dtoList;
        }

        private List<BookCategory> MaptoBookCategories(BookCreationDTO dTO, Book book)
        {
            List<BookCategory> dtoList = new List<BookCategory>();

            if (dTO.CategoryIds == null) { return dtoList; }

            foreach (var item in dTO.CategoryIds)
            {
                dtoList.Add(new BookCategory
                {
                    CategoryId = item
                });
            }

            return dtoList;
        }

        private List<ShopDTO> MapToShopDTO(Book book, BookDTO dto)
        {
            List<ShopDTO> dtoList = new List<ShopDTO>();

            if (book.BooksShops != null)
            {
                foreach (var item in book.BooksShops)
                {
                    dtoList.Add(new ShopDTO
                    {
                        Id = item.ShopId,
                        Name = item.Shop.Name,
                        Latitude = item.Shop.Loation.Y,
                        Longitude =  item.Shop.Loation.X

                    }) ;

                }
            }



            return dtoList;
        }

        private List<AuthorBookDto> MapToAuthroDTO(Book book, BookDTO dto)
        {
            List<AuthorBookDto> dtoList = new List<AuthorBookDto>();

            if (book.BookAuthors != null)
            {
                foreach (var item in book.BookAuthors)
                {
                    dtoList.Add(new AuthorBookDto
                    { Id = item.AuthorId, Name = item.Author.Name,Picture=item.Author.Picture});

                }
            }



            return dtoList;
        }

        private List<CategoryDTO> MapToCategoryDTO(Book book,BookDTO dto)
        {
            List<CategoryDTO> dtoList = new List<CategoryDTO>();

            if(book.BookCategories!=null)
            {
                foreach (var item in book.BookCategories)
                {
                    dtoList.Add(new CategoryDTO { Id = item.CategoryId, Name = item.Category.Name });

                }
            }



            return dtoList;
        }
    }
}
