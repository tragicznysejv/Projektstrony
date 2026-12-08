using BookSystem.Model;
using BookSystem.UI.AspNet.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace BookSystem.Tests;

/// <summary>
/// Testy listy autorów: wyszukiwanie po imieniu i nazwisku oraz szczegóły autora.
/// </summary>
public class AuthorsControllerTests
{
    private static IEnumerable<Author> AuthorsFrom(IActionResult result)
    {
        var view = Assert.IsType<ViewResult>(result);
        return Assert.IsAssignableFrom<IEnumerable<Author>>(view.Model);
    }

    [Fact]
    public async Task Index_SearchByLastName_ReturnsAuthor()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new AuthorsController(context);

        var authors = AuthorsFrom(await controller.Index("Tokarczuk"));

        Assert.Equal("Olga", Assert.Single(authors).FirstName);
    }

    [Fact]
    public async Task Index_SearchByFirstName_ReturnsAuthor()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new AuthorsController(context);

        var authors = AuthorsFrom(await controller.Index("Andrzej"));

        Assert.Equal("Sapkowski", Assert.Single(authors).LastName);
    }

    [Fact]
    public async Task Index_NoSearch_ReturnsAllAuthors()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new AuthorsController(context);

        var authors = AuthorsFrom(await controller.Index(searchString: null!));

        Assert.Equal(2, authors.Count());
    }

    [Fact]
    public async Task Details_ExistingAuthor_IncludesTheirBooks()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new AuthorsController(context);

        var view = Assert.IsType<ViewResult>(await controller.Details(1));

        var author = Assert.IsType<Author>(view.Model);
        Assert.Equal(2, author.Books.Count);
    }

    [Fact]
    public async Task Details_NonExistingAuthor_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new AuthorsController(context);

        Assert.IsType<NotFoundResult>(await controller.Details(999));
    }
}
