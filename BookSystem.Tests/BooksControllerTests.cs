using BookSystem.Model;
using BookSystem.UI.AspNet.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace BookSystem.Tests;

/// <summary>
/// Testy katalogu książek: wyszukiwanie i strona szczegółów.
/// </summary>
public class BooksControllerTests
{
    private static IEnumerable<Book> BooksFrom(IActionResult result)
    {
        var view = Assert.IsType<ViewResult>(result);
        return Assert.IsAssignableFrom<IEnumerable<Book>>(view.Model);
    }

    [Fact]
    public async Task Index_NoSearch_ReturnsAllBooks()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new BooksController(context).WithUser(null);

        var books = BooksFrom(await controller.Index(searchString: null!));

        Assert.Equal(3, books.Count());
    }

    [Fact]
    public async Task Index_SearchByTitle_ReturnsMatchingBook()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new BooksController(context).WithUser(null);

        var books = BooksFrom(await controller.Index("Bieguni"));

        Assert.Equal("Bieguni", Assert.Single(books).Title);
    }

    [Fact]
    public async Task Index_SearchByAuthorLastName_ReturnsAuthorsBooks()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new BooksController(context).WithUser(null);

        var books = BooksFrom(await controller.Index("Sapkowski"));

        Assert.Equal(2, books.Count());
        Assert.All(books, b => Assert.Equal(1, b.AuthorId));
    }

    [Fact]
    public async Task Index_SearchWithNoMatch_ReturnsEmptyList()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new BooksController(context).WithUser(null);

        var books = BooksFrom(await controller.Index("Nieistniejący tytuł"));

        Assert.Empty(books);
    }

    [Fact]
    public async Task Details_NullId_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new BooksController(context).WithUser(null);

        Assert.IsType<NotFoundResult>(await controller.Details(null));
    }

    [Fact]
    public async Task Details_NonExistingBook_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new BooksController(context).WithUser(null);

        Assert.IsType<NotFoundResult>(await controller.Details(999));
    }

    [Fact]
    public async Task Details_ExistingBook_ReturnsBookWithAuthor()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new BooksController(context).WithUser(null);

        var view = Assert.IsType<ViewResult>(await controller.Details(3));

        var book = Assert.IsType<Book>(view.Model);
        Assert.Equal("Bieguni", book.Title);
        Assert.Equal("Tokarczuk", book.Author?.LastName);
    }

    [Fact]
    public async Task Details_LoggedUser_GetsCurrentShelfStateForForm()
    {
        using var context = TestHelpers.CreateSeededContext();
        await new ShelfsController(context).WithUser(TestHelpers.UserId).UpdateShelf(1, ShelfStatus.Read, isFavourite: true);

        var controller = new BooksController(context).WithUser(TestHelpers.UserId);
        var view = Assert.IsType<ViewResult>(await controller.Details(1));

        var shelf = Assert.IsType<Shelf>(view.ViewData["CurrentShelf"]);
        Assert.Equal(ShelfStatus.Read, shelf.Status);
        Assert.True(shelf.IsFavourite);
    }

    [Fact]
    public async Task Details_Guest_HasNoShelfState()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new BooksController(context).WithUser(null);

        var view = Assert.IsType<ViewResult>(await controller.Details(1));

        Assert.Null(view.ViewData["CurrentShelf"]);
    }
}
