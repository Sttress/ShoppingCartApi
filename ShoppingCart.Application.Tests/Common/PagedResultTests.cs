using ShoppingCart.Application.Common;

namespace ShoppingCart.Application.Tests.Common;

public class PagedResultTests
{
    [Theory]
    [InlineData(20, 10, 2)]
    [InlineData(21, 10, 3)]
    [InlineData(0, 10, 0)]
    [InlineData(1, 10, 1)]
    public void TotalPages_CalculatesCorrectly(int totalCount, int pageSize, int expectedTotalPages)
    {
        var result = new PagedResult<int>([], 1, pageSize, totalCount);

        Assert.Equal(expectedTotalPages, result.TotalPages);
    }

    [Fact]
    public void HasPreviousPage_WhenOnFirstPage_ReturnsFalse()
    {
        var result = new PagedResult<int>([], 1, 10, 30);

        Assert.False(result.HasPreviousPage);
    }

    [Fact]
    public void HasPreviousPage_WhenNotOnFirstPage_ReturnsTrue()
    {
        var result = new PagedResult<int>([], 2, 10, 30);

        Assert.True(result.HasPreviousPage);
    }

    [Fact]
    public void HasNextPage_WhenOnLastPage_ReturnsFalse()
    {
        var result = new PagedResult<int>([], 3, 10, 30);

        Assert.False(result.HasNextPage);
    }

    [Fact]
    public void HasNextPage_WhenNotOnLastPage_ReturnsTrue()
    {
        var result = new PagedResult<int>([], 1, 10, 30);

        Assert.True(result.HasNextPage);
    }
}
