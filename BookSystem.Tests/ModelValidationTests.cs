using System.ComponentModel.DataAnnotations;
using BookSystem.Model;

namespace BookSystem.Tests;

/// <summary>
/// Testy reguł walidacji zapisanych w modelach (atrybuty [Required], [Range], [Url]).
/// </summary>
public class ModelValidationTests
{
    private static bool IsValid(object model)
    {
        var context = new ValidationContext(model);
        return Validator.TryValidateObject(model, context, new List<ValidationResult>(), validateAllProperties: true);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    public void Comment_RatingFrom1To5_IsValid(int rating)
    {
        var comment = new Comment { UserId = "u", BookId = 1, Description = "Opis", Rating = rating, PublishDate = DateTime.Now };

        Assert.True(IsValid(comment));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(-1)]
    public void Comment_RatingOutsideRange_IsInvalid(int rating)
    {
        var comment = new Comment { UserId = "u", BookId = 1, Description = "Opis", Rating = rating, PublishDate = DateTime.Now };

        Assert.False(IsValid(comment));
    }

    [Fact]
    public void Comment_WithoutDescription_IsInvalid()
    {
        var comment = new Comment { UserId = "u", BookId = 1, Description = null, Rating = 4, PublishDate = DateTime.Now };

        Assert.False(IsValid(comment));
    }

    [Fact]
    public void Book_WithoutTitle_IsInvalid()
    {
        var book = new Book { Title = null, AuthorId = 1, ISBN = "123", PublishDate = DateTime.Today };

        Assert.False(IsValid(book));
    }

    [Fact]
    public void Book_WithInvalidCoverUrl_IsInvalid()
    {
        var book = new Book { Title = "T", AuthorId = 1, ISBN = "123", PublishDate = DateTime.Today, CoverUrl = "to nie jest link" };

        Assert.False(IsValid(book));
    }

    [Fact]
    public void Book_WithOpenLibraryCoverUrl_IsValid()
    {
        var book = new Book { Title = "T", AuthorId = 1, ISBN = "123", PublishDate = DateTime.Today, CoverUrl = "https://covers.openlibrary.org/b/id/12345-L.jpg" };

        Assert.True(IsValid(book));
    }
}
