using G_NET106_efcore_01.Models;

namespace G_NET106_efcore_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BookstoreDbContext();

                var category = new Category
                {
                    Name = "Software Eng",
                    Description = "Books about software ",
                    IsActive = true
                };
                var author = new Author
                {
                    FirstName = "Essam",
                    LastName = "Sleem",
                    Email = "essamsleem2006@gmail.com",
                    Biography = "Software engineer and author",
                    DateOfBirth = new DateOnly(2006, 2, 14)
                };
                var book = new Book
                {
                    Title = "OS1",
                    ISBN = "111222333444555",
                    Price = 70.12m,
                    NumberOfPages = 1000,
                    PublishedYear = 2015,
                    IsInStock = true
                };

                context.Categories.Add(category);
                context.Authors.Add(author);
                context.Books.Add(book);
                context.SaveChanges();

            }
    }
}
