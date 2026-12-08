using BookSystem.Model;
using BookSystem.UI.AspNet.Controllers;
using BookSystem.UI.AspNet.Data;
using Microsoft.AspNetCore.Mvc;

namespace BookSystem.Tests;

/// <summary>
/// Testy recenzji: dodawanie (jedna ocena na książkę), edycja tylko własnych, usuwanie przez autora lub admina.
/// </summary>
public class CommentsControllerTests
{
    private static Comment NewComment(int bookId = 1, int rating = 5) => new()
    {
        BookId = bookId,
        Title = "Świetna",
        Description = "Polecam każdemu.",
        Rating = rating
    };

    [Fact]
    public async Task Create_ValidComment_SavesItAndRedirectsToBook()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new CommentsController(context).WithUser(TestHelpers.UserId);

        var result = await controller.Create(NewComment());

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal("Books", redirect.ControllerName);

        var saved = Assert.Single(context.Comments);
        Assert.Equal(TestHelpers.UserId, saved.UserId);   // UserId bierze się z zalogowanego użytkownika
        Assert.NotEqual(default, saved.PublishDate);      // data ustawiana automatycznie
    }

    [Fact]
    public async Task Create_SecondReviewOfSameBook_IsRejected()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new CommentsController(context).WithUser(TestHelpers.UserId);
        await controller.Create(NewComment());

        var result = await controller.Create(NewComment(rating: 1));

        Assert.IsType<ViewResult>(result);                // wraca do formularza z błędem
        Assert.False(controller.ModelState.IsValid);
        Assert.Single(context.Comments);                  // w bazie nadal jedna recenzja
    }

    [Fact]
    public async Task Create_DifferentUsersCanReviewSameBook()
    {
        using var context = TestHelpers.CreateSeededContext();

        await new CommentsController(context).WithUser(TestHelpers.UserId).Create(NewComment());
        await new CommentsController(context).WithUser(TestHelpers.OtherUserId).Create(NewComment());

        Assert.Equal(2, context.Comments.Count());
    }

    [Fact]
    public async Task Create_NonExistingBook_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new CommentsController(context).WithUser(TestHelpers.UserId);

        var result = await controller.Create(NewComment(bookId: 999));

        Assert.IsType<NotFoundResult>(result);
        Assert.Empty(context.Comments);
    }

    [Fact]
    public async Task EditGet_SomeoneElsesComment_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateSeededContext();
        await new CommentsController(context).WithUser(TestHelpers.OtherUserId).Create(NewComment());
        var commentId = context.Comments.Single().CommentId;

        var result = await new CommentsController(context).WithUser(TestHelpers.UserId).Edit(commentId);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task EditPost_OwnComment_UpdatesRatingAndText()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new CommentsController(context).WithUser(TestHelpers.UserId);
        await controller.Create(NewComment(rating: 5));
        var comment = context.Comments.Single();

        var edited = new Comment
        {
            CommentId = comment.CommentId,
            BookId = comment.BookId,
            Title = "Po namyśle",
            Description = "Jednak średnia.",
            Rating = 3
        };
        var result = await controller.Edit(comment.CommentId, edited);

        Assert.IsType<RedirectToActionResult>(result);
        var saved = context.Comments.Single();
        Assert.Equal(3, saved.Rating);
        Assert.Equal("Jednak średnia.", saved.Description);
    }

    [Fact]
    public async Task EditPost_IdMismatch_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new CommentsController(context).WithUser(TestHelpers.UserId);

        var result = await controller.Edit(1, new Comment { CommentId = 2, Description = "x", Rating = 3 });

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ByAuthor_RemovesComment()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new CommentsController(context).WithUser(TestHelpers.UserId);
        await controller.Create(NewComment());

        var result = await controller.Delete(context.Comments.Single().CommentId);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Empty(context.Comments);
    }

    [Fact]
    public async Task Delete_ByAdmin_RemovesSomeoneElsesComment()
    {
        using var context = TestHelpers.CreateSeededContext();
        await new CommentsController(context).WithUser(TestHelpers.UserId).Create(NewComment());

        var admin = new CommentsController(context).WithUser(TestHelpers.AdminId, AppRoles.Admin, AppRoles.User);
        var result = await admin.Delete(context.Comments.Single().CommentId);

        Assert.IsType<RedirectToActionResult>(result);
        Assert.Empty(context.Comments);
    }

    [Fact]
    public async Task Delete_ByOtherRegularUser_IsForbidden()
    {
        using var context = TestHelpers.CreateSeededContext();
        await new CommentsController(context).WithUser(TestHelpers.UserId).Create(NewComment());

        var stranger = new CommentsController(context).WithUser(TestHelpers.OtherUserId, AppRoles.User);
        var result = await stranger.Delete(context.Comments.Single().CommentId);

        Assert.IsType<ForbidResult>(result);
        Assert.Single(context.Comments);                  // recenzja nadal istnieje
    }

    [Fact]
    public async Task Delete_NonExistingComment_ReturnsNotFound()
    {
        using var context = TestHelpers.CreateSeededContext();
        var controller = new CommentsController(context).WithUser(TestHelpers.AdminId, AppRoles.Admin);

        var result = await controller.Delete(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
