using InterviewReview.Domain.Services;
using InterviewReview.Domain.Entities;
using Xunit;

namespace InterviewReview.Tests;

// ISSUE: The entire test suite is one file of shallow tests. No coverage of controllers,
// security, validation, or the Blazor layer. Tests assert trivialities and implementation
// details rather than meaningful behaviour.
public class UnitTest1
{
    // ISSUE: a test that asserts nothing meaningful — always passes.
    [Fact]
    public void Test1()
    {
        Assert.True(true);
    }

    // ISSUE: tests a hardcoded constant, not behaviour. Adds false confidence to coverage.
    [Fact]
    public void TwoPlusTwo()
    {
        var x = 2 + 2;
        Assert.Equal(4, x);
    }

    // ISSUE: no Arrange/Act/Assert separation, no edge cases (empty order, null, negative
    // quantities, VIP path, tax/shipping boundaries). Only asserts the magic string.
    [Fact]
    public void ProcessOrder_ReturnsOk()
    {
        var processor = new OrderProcessor();
        var order = new Order
        {
            Items = { new OrderItem { UnitPrice = 10, Quantity = 1 } }
        };
        var result = processor.ProcessOrder(order);
        Assert.Equal("OK", result);
    }
}
