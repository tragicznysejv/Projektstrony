using System.Security.Claims;
using BookSystem.Database;
using BookSystem.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace BookSystem.Tests;

/// <summary>
/// Wspólne narzędzia dla testów: baza danych w pamięci, przykładowe dane
/// i "udawany" zalogowany użytkownik.
/// </summary>
public static class TestHelpers
{
    public const string UserId = "user-1";
    public const string OtherUserId = "user-2";
    public const string AdminId = "admin-1";

    /// <summary>
    /// Tworzy nową, pustą bazę w pamięci RAM. Każdy test dostaje własną bazę
    /// (unikalna nazwa), więc testy nie wpływają na siebie nawzajem.
    /// </summary>
    public static BookSystemDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<BookSystemDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new BookSystemDbContext(options);
    }

    /// <summary>
    /// Wypełnia bazę małym zestawem danych: 2 autorów, 3 książki, 3 użytkowników.
    /// </summary>
    public static BookSystemDbContext CreateSeededContext()
    {
        var context = CreateContext();

        var sapkowski = new Author { AuthorId = 1, FirstName = "Andrzej", LastName = "Sapkowski" };
        var tokarczuk = new Author { AuthorId = 2, FirstName = "Olga", LastName = "Tokarczuk" };
        context.Authors.AddRange(sapkowski, tokarczuk);

        context.Books.AddRange(
            new Book { BookId = 1, Title = "Ostatnie życzenie", AuthorId = 1, ISBN = "111", PublishDate = new DateTime(1993, 1, 1) },
            new Book { BookId = 2, Title = "Miecz przeznaczenia", AuthorId = 1, ISBN = "222", PublishDate = new DateTime(1992, 1, 1) },
            new Book { BookId = 3, Title = "Bieguni", AuthorId = 2, ISBN = "333", PublishDate = new DateTime(2007, 1, 1) });

        context.Users.AddRange(
            new User { Id = UserId, UserName = "anna@test.pl", FirstName = "Anna", LastName = "Nowak" },
            new User { Id = OtherUserId, UserName = "jan@test.pl", FirstName = "Jan", LastName = "Kowalski" },
            new User { Id = AdminId, UserName = "admin@test.pl", FirstName = "Admin", LastName = "Systemu" });

        context.SaveChanges();
        return context;
    }

    /// <summary>
    /// Ustawia w kontrolerze "zalogowanego" użytkownika o podanym Id i rolach.
    /// Gdy userId == null, użytkownik jest gościem (niezalogowany).
    /// </summary>
    public static T WithUser<T>(this T controller, string? userId, params string[] roles) where T : Controller
    {
        ClaimsPrincipal principal;

        if (userId == null)
        {
            principal = new ClaimsPrincipal(new ClaimsIdentity());
        }
        else
        {
            var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId) };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
        }

        var httpContext = new DefaultHttpContext { User = principal };
        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        controller.TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider());
        return controller;
    }

    /// <summary>
    /// Atrapa magazynu TempData (komunikaty "Recenzja została usunięta." itp.).
    /// </summary>
    private sealed class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
        }
    }
}
