using BookSystem.Model;
using BookSystem.UI.AspNet.Controllers;
using BookSystem.UI.AspNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookSystem.Tests;

/// <summary>
/// Testy strony głównej: lista najnowszych książek, polityka prywatności i strona błędu.
/// </summary>
public class HomeControllerTests
{
    [Fact]
    public async Task Index_ReturnsAtMostTenNewestBooks()
    {
        using var context = TestHelpers.CreateContext();
        context.Authors.Add(new Author { AuthorId = 1, FirstName = "Jan", LastName = "Testowy" });
        for (int i = 1; i <= 12; i++)
        {
            context.Books.Add(new Book
            {
                BookId = i,
                Title = $"Książka {i}",
                AuthorId = 1,
                ISBN = $"isbn-{i}",
                PublishDate = new DateTime(2000 + i, 1, 1)
            });
        }
        context.SaveChanges();
        var controller = new HomeController(context).WithUser(null);

        var view = Assert.IsType<ViewResult>(await controller.Index());

        var books = Assert.IsAssignableFrom<IEnumerable<Book>>(view.Model).ToList();
        Assert.Equal(10, books.Count);
        Assert.Equal("Książka 12", books.First().Title);   // najnowsza na początku
        Assert.DoesNotContain(books, b => b.Title == "Książka 1" || b.Title == "Książka 2");
    }

    [Fact]
    public void Privacy_ReturnsView()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new HomeController(context).WithUser(null);

        Assert.IsType<ViewResult>(controller.Privacy());
    }

    [Fact]
    public void Error_ReturnsViewWithRequestId()
    {
        using var context = TestHelpers.CreateContext();
        var controller = new HomeController(context).WithUser(null);

        var view = Assert.IsType<ViewResult>(controller.Error());

        var model = Assert.IsType<ErrorViewModel>(view.Model);
        Assert.False(string.IsNullOrEmpty(model.RequestId));
    }
}
