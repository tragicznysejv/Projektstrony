using BookSystem.Model;
using BookSystem.UI.AspNet.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace BookSystem.Tests;

/// <summary>
/// Testy wirtualnej półki: dodawanie, aktualizacja statusu i ulubionych, usuwanie.
/// </summary>
public class ShelfsControllerTests
{
    [Fact]
    public async Task UpdateShelf_NewBook_AddsShelfEntry()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new ShelfsController(context).WithUser(TestHelpers.UserId);

        var result = await controller.UpdateShelf(1, ShelfStatus.Reading, isFavourite: true);

        Assert.IsType<RedirectToActionResult>(result);
        var shelf = Assert.Single(context.Shelfs);
        Assert.Equal(ShelfStatus.Reading, shelf.Status);
        Assert.True(shelf.IsFavourite);
        Assert.Equal(TestHelpers.UserId, shelf.UserId);
    }

    [Fact]
    public async Task UpdateShelf_SameBookAgain_UpdatesInsteadOfDuplicating()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new ShelfsController(context).WithUser(TestHelpers.UserId);
        await controller.UpdateShelf(1, ShelfStatus.PlanToRead, isFavourite: false);

        await controller.UpdateShelf(1, ShelfStatus.Read, isFavourite: true);

        var shelf = Assert.Single(context.Shelfs);         // nadal jeden wpis
        Assert.Equal(ShelfStatus.Read, shelf.Status);
        Assert.True(shelf.IsFavourite);
    }

    [Fact]
    public async Task UpdateShelf_NonExistingBook_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new ShelfsController(context).WithUser(TestHelpers.UserId);

        var result = await controller.UpdateShelf(999, ShelfStatus.Read);

        Assert.IsType<NotFoundResult>(result);
        Assert.Empty(context.Shelfs);
    }

    [Fact]
    public async Task UpdateShelf_WithoutLoggedUser_ReturnsUnauthorized()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new ShelfsController(context).WithUser(null);

        var result = await controller.UpdateShelf(1, ShelfStatus.Read);

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Index_ShowsOnlyCurrentUsersShelf()
    {
        using var context = TestHelpers.CreateSeededContext();
        await new ShelfsController(context).WithUser(TestHelpers.UserId).UpdateShelf(1, ShelfStatus.Read);
        await new ShelfsController(context).WithUser(TestHelpers.OtherUserId).UpdateShelf(2, ShelfStatus.Read);

        var result = await new ShelfsController(context).WithUser(TestHelpers.UserId).Index();

        var view = Assert.IsType<ViewResult>(result);
        var shelf = Assert.Single(Assert.IsAssignableFrom<IEnumerable<Shelf>>(view.Model));
        Assert.Equal(1, shelf.BookId);
    }

    [Fact]
    public async Task RemoveFromShelf_RemovesOnlyOwnEntry()
    {
        using var context = TestHelpers.CreateSeededContext();
        await new ShelfsController(context).WithUser(TestHelpers.UserId).UpdateShelf(1, ShelfStatus.Read);
        await new ShelfsController(context).WithUser(TestHelpers.OtherUserId).UpdateShelf(1, ShelfStatus.Read);

        await new ShelfsController(context).WithUser(TestHelpers.UserId).RemoveFromShelfsConfirmed(1);

        var remaining = Assert.Single(context.Shelfs);     // wpis drugiego użytkownika został
        Assert.Equal(TestHelpers.OtherUserId, remaining.UserId);
    }

    [Fact]
    public async Task RemoveFromShelfGet_BookNotOnShelf_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new ShelfsController(context).WithUser(TestHelpers.UserId);

        var result = await controller.RemoveFromShelf(1);

        Assert.IsType<NotFoundResult>(result);
    }
}
