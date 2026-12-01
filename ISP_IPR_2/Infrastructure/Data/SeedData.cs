using ISP_IPR_2.Domain;
using Microsoft.EntityFrameworkCore;

namespace ISP_IPR_2.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.Authors.AnyAsync()) return;

        var authors = new List<Author>
        {
            new() { FullName = "Фёдор Достоевский", BirthDate = new DateTime(1821, 11, 11) },
            new() { FullName = "Джоан Роулинг", BirthDate = new DateTime(1965, 7, 31) },
            new() { FullName = "Стивен Кинг", BirthDate = new DateTime(1947, 9, 21) }
        };

        await context.Authors.AddRangeAsync(authors);
        await context.SaveChangesAsync();

        var books = new List<Book>
        {
            // Достоевский
            new() { Title = "Преступление и наказание", Rating = 4.8, Pages = 672, PublishedYear = 1866, Genre = "Роман", AuthorId = authors[0].Id },
            new() { Title = "Идиот", Rating = 4.5, Pages = 640, PublishedYear = 1869, Genre = "Роман", AuthorId = authors[0].Id },
            new() { Title = "Братья Карамазовы", Rating = 4.9, Pages = 796, PublishedYear = 1880, Genre = "Роман", AuthorId = authors[0].Id },

            // Роулинг
            new() { Title = "Гарри Поттер и философский камень", Rating = 4.7, Pages = 309, PublishedYear = 1997, Genre = "Фэнтези", AuthorId = authors[1].Id },
            new() { Title = "Гарри Поттер и Тайная комната", Rating = 4.6, Pages = 341, PublishedYear = 1998, Genre = "Фэнтези", AuthorId = authors[1].Id },
            new() { Title = "Гарри Поттер и узник Азкабана", Rating = 4.8, Pages = 435, PublishedYear = 1999, Genre = "Фэнтези", AuthorId = authors[1].Id },
            new() { Title = "Гарри Поттер и Орден Феникса", Rating = 4.4, Pages = 766, PublishedYear = 2003, Genre = "Фэнтези", AuthorId = authors[1].Id },

            // Кинг
            new() { Title = "Сияние", Rating = 4.6, Pages = 447, PublishedYear = 1977, Genre = "Хоррор", AuthorId = authors[2].Id },
            new() { Title = "Оно", Rating = 4.5, Pages = 1138, PublishedYear = 1986, Genre = "Хоррор", AuthorId = authors[2].Id },
            new() { Title = "Зелёная миля", Rating = 4.7, Pages = 592, PublishedYear = 1996, Genre = "Драма", AuthorId = authors[2].Id }
        };

        await context.Books.AddRangeAsync(books);
        await context.SaveChangesAsync();
    }
}