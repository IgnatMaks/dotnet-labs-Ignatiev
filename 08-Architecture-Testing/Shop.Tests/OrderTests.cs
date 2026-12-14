using Microsoft.EntityFrameworkCore;
using Moq;
using Shop.BLL;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.Tests;

internal static class TestDb
{
    public static async Task<AppDbContext> OpenAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:").Options;
        var db = new AppDbContext(options);
        await db.Database.OpenConnectionAsync();
        await db.Database.EnsureCreatedAsync();
        return db;
    }
}

internal static class TestData
{
    public static ICurrentUser Actor(string role = RoleNames.Staff, int id = 3)
    {
        var mock = new Mock<ICurrentUser>();
        mock.SetupGet(x => x.Role).Returns(role);
        mock.SetupGet(x => x.Id).Returns(id);
        return mock.Object;
    }

    public static async Task Seed(AppDbContext db, int quantity = 0)
    {
        var role = new Role { Name = RoleNames.Customer };
        for (int i = 1; i <= 2; i++)
        {
            var customer = new Customer
            {
                Id = i, FullName = $"Клієнт {i}",
                User = new User
                {
                    Id = i + 2, Email = $"c{i}@example.com", Role = role
                }
            };
            db.Orders.Add(new Order { Id = i, Customer = customer });
        }
        db.Products.Add(new Product
        {
            Id = 1, Sku = "USB-1", Name = "Кабель",
            Price = 125.50m, Stock = 5, Category = new Category { Name = "USB" }
        });
        if (quantity > 0)
            db.OrderItems.Add(new OrderItem
            {
                Id = 1, OrderId = 1, ProductId = 1,
                UnitPrice = 125.50m, Quantity = quantity
            });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }
}

public class OrderTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [Fact]
    public async Task Add_CopiesPrice_WithoutReservingStock()
    {
        await using var db = await TestDb.OpenAsync();
        await TestData.Seed(db);
        var handler = new AddOrderItemHandler(db, TestData.Actor());
        var item = await handler.Handle(new(1, new(1, 2)), Ct);
        db.ChangeTracker.Clear();
        Assert.Equal(251m, item.Total);
        Assert.Equal(125.50m, (await db.OrderItems.SingleAsync()).UnitPrice);
        Assert.Equal(5, (await db.Products.SingleAsync()).Stock);
    }

    [Fact]
    public async Task Add_MissingOrder_ThrowsNotFound()
    {
        await using var db = await TestDb.OpenAsync();
        await TestData.Seed(db);
        var handler = new AddOrderItemHandler(db, TestData.Actor());
        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new(99, new(1, 2)), Ct));
    }

    [Fact]
    public async Task Add_ExcessQuantity_ThrowsBusinessRule()
    {
        await using var db = await TestDb.OpenAsync();
        await TestData.Seed(db);
        var handler = new AddOrderItemHandler(db, TestData.Actor());
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.Handle(new(1, new(1, 6)), Ct));
        Assert.False(await db.OrderItems.AnyAsync());
    }

    [Fact]
    public async Task Confirm_DeductsStock()
    {
        await using var db = await TestDb.OpenAsync();
        await TestData.Seed(db, 3);
        await new ConfirmOrderHandler(db, TestData.Actor()).Handle(new(1), Ct);
        db.ChangeTracker.Clear();
        Assert.Equal(2, (await db.Products.SingleAsync()).Stock);
        Assert.Equal(OrderStatus.Confirmed, (await db.Orders.FindAsync(1))!.Status);
    }

    [Fact]
    public async Task Confirm_MissingOrder_ThrowsNotFound()
    {
        await using var db = await TestDb.OpenAsync();
        var handler = new ConfirmOrderHandler(db, TestData.Actor());
        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.Handle(new(99), Ct));
    }

    [Fact]
    public async Task Confirm_EmptyOrder_ThrowsBusinessRule()
    {
        await using var db = await TestDb.OpenAsync();
        await TestData.Seed(db);
        var handler = new ConfirmOrderHandler(db, TestData.Actor());
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.Handle(new(1), Ct));
    }

    [Fact]
    public async Task GetOrders_CustomerSeesOwn_EvenWithForeignFilter()
    {
        await using var db = await TestDb.OpenAsync();
        await TestData.Seed(db);
        var actor = TestData.Actor(RoleNames.Customer);
        var page = await new GetOrdersHandler(db, actor).Handle(
            new(new OrderQuery { CustomerId = 2 }, false), Ct);
        Assert.Equal(1, Assert.Single(page.Items).CustomerId);
    }

    [Fact]
    public async Task GetOrders_StaffSeesAll()
    {
        await using var db = await TestDb.OpenAsync();
        await TestData.Seed(db);
        var handler = new GetOrdersHandler(db, TestData.Actor());
        var page = await handler.Handle(new(new OrderQuery(), false), Ct);
        Assert.Equal(2, page.TotalCount);
        Assert.Equal(new[] { 1, 2 }, page.Items.Select(x => x.CustomerId));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Cancel_RestoresOnlyDeductedStock(bool confirm)
    {
        await using var db = await TestDb.OpenAsync();
        await TestData.Seed(db, 2);
        var actor = TestData.Actor();
        if (confirm)
            await new ConfirmOrderHandler(db, actor).Handle(new(1), Ct);
        await new CancelOrderHandler(db, actor).Handle(new(1), Ct);
        db.ChangeTracker.Clear();
        Assert.Equal(5, (await db.Products.SingleAsync()).Stock);
        Assert.Equal(OrderStatus.Cancelled, (await db.Orders.FindAsync(1))!.Status);
    }

    [Fact]
    public async Task Update_ExcessQuantity_PreservesOriginal()
    {
        await using var db = await TestDb.OpenAsync();
        await TestData.Seed(db, 2);
        var handler = new UpdateOrderItemHandler(db, TestData.Actor());
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.Handle(new(1, 1, new(6)), Ct));
        db.ChangeTracker.Clear();
        Assert.Equal(2, (await db.OrderItems.SingleAsync()).Quantity);
    }

    [Fact]
    public async Task Create_UsesClockAndCurrentProfile()
    {
        await using var db = await TestDb.OpenAsync();
        await TestData.Seed(db);
        var clock = new Mock<TimeProvider>();
        var now = DateTimeOffset.Parse("2026-12-01T10:00:00Z");
        clock.Setup(x => x.GetUtcNow()).Returns(now);
        var actor = TestData.Actor(RoleNames.Customer);
        var handler = new CreateOrderHandler(db, actor, clock.Object);
        var order = await handler.Handle(new(new CreateOrderDto(2)), Ct);
        Assert.Equal(now.UtcDateTime, order.CreatedAt);
        Assert.Equal(1, order.CustomerId);
    }
}
