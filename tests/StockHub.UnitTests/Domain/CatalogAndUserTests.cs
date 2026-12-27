using System;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;
using Xunit;

namespace StockHub.UnitTests.Domain;

public class CatalogAndUserTests
{
    [Fact]
    public void Category_ShouldBeCreatedAndRenamed()
    {
        var category = new Category("  Dien tu  ");

        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal("Dien tu", category.Name);

        category.Rename("Thiet bi dien tu");

        Assert.Equal("Thiet bi dien tu", category.Name);
        Assert.NotNull(category.UpdatedAtUtc);
    }

    [Fact]
    public void Category_InvalidName_ShouldBeRejected()
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new Category(""));

        Assert.ThrowsAny<ArgumentException>(
            () => new Category(new string('A', 101)));
    }

    [Fact]
    public void Product_ShouldBeCreatedAndUpdated()
    {
        var categoryId = Guid.NewGuid();

        var product = new Product(
            "SP001",
            "Ban phim",
            categoryId,
            "Cai");

        Assert.Equal("SP001", product.SKU);
        Assert.Equal("Ban phim", product.Name);
        Assert.Equal(categoryId, product.CategoryId);
        Assert.Equal("Cai", product.Unit);

        product.Update(
            "SP002",
            "Chuot may tinh",
            categoryId,
            "Hop");

        Assert.Equal("SP002", product.SKU);
        Assert.Equal("Chuot may tinh", product.Name);
        Assert.Equal("Hop", product.Unit);
        Assert.NotNull(product.UpdatedAtUtc);
    }

    [Fact]
    public void Product_InvalidInformation_ShouldBeRejected()
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new Product(
                "", "Ban phim", Guid.NewGuid(), "Cai"));

        Assert.ThrowsAny<ArgumentException>(
            () => new Product(
                "SP001", "Ban phim", Guid.Empty, "Cai"));
    }

    [Fact]
    public void Warehouse_ShouldBeCreatedAndUpdated()
    {
        var warehouse = new Warehouse(
            "KHO01",
            "Kho trung tam",
            "Dong Nai");

        Assert.Equal("KHO01", warehouse.Code);
        Assert.Equal("Kho trung tam", warehouse.Name);
        Assert.Equal("Dong Nai", warehouse.Address);

        warehouse.Update(
            "KHO02",
            "Kho phu",
            "TP HCM");

        Assert.Equal("KHO02", warehouse.Code);
        Assert.Equal("Kho phu", warehouse.Name);
        Assert.Equal("TP HCM", warehouse.Address);
        Assert.NotNull(warehouse.UpdatedAtUtc);
    }

    [Fact]
    public void Warehouse_InvalidInformation_ShouldBeRejected()
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new Warehouse(
                "", "Kho trung tam", "Dong Nai"));
    }

    [Fact]
    public void User_ShouldBeCreatedAndUpdated()
    {
        var user = new User("Tran Tuan Duy");

        Assert.Equal("Tran Tuan Duy", user.FullName);
        Assert.True(user.IsActive);

        user.UpdateFullName("Tuan Duy");

        Assert.Equal("Tuan Duy", user.FullName);

        user.Deactivate();

        Assert.False(user.IsActive);

        user.Activate();

        Assert.True(user.IsActive);
        Assert.NotNull(user.UpdatedAtUtc);
    }

    [Fact]
    public void User_InvalidName_ShouldBeRejected()
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new User(""));

        Assert.ThrowsAny<ArgumentException>(
            () => new User(new string('A', 151)));
    }

    [Fact]
    public void UserRoleNames_ShouldReturnCorrectRole()
    {
        Assert.Equal(
            "Admin",
            UserRoleNames.GetName(UserRole.Admin));

        Assert.Equal(
            "WarehouseStaff",
            UserRoleNames.GetName(UserRole.WarehouseStaff));

        Assert.Equal(
            "Accountant",
            UserRoleNames.GetName(UserRole.Accountant));
    }
}