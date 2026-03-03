using Xunit;
using System.Collections.Generic;
using GildedRoseKata;

namespace GildedRoseTests;

public class GildedRoseTest
{
    private static (GildedRose app, Item item) CreateAppWithSingleItem(string name, int sellIn, int quality)
    {
        var item = new Item { Name = name, SellIn = sellIn, Quality = quality };
        var app = new GildedRose(new List<Item> { item });
        return (app, item);
    }

    //Test case reduction qualité article normal
    //Cas 1 : article normal reduire sellin de 1 et qualité de 1 si sellin >= 0 (par contre qualité ne peut pas être négative)
    //Cas 2 : article normal reduire sellin de 1 et qualité de 2 si sellin < 0 (par contre qualité ne peut pas être négative)
    //Cas 3 : Aged Brie augmente de 1 la qualité si sellin >= 0 et de 2 si sellin < 0 (par contre qualité ne peut pas être supérieure à 50)
    //Cas 4 : Sulfuras ne change pas de qualité ni de sellin
    //Cas 5 : Backstage passes augmente de 1 la qualité si sellin > 10, de 2 si 6 <= sellin <= 10, de 3 si 1 <= sellin <= 5 et tombe à 0 si sellin <= 0
    //Cas 6 : Conjured diminue de 2 la qualité si sellin >= 0 et de 4 si sellin < 0 (par contre qualité ne peut pas être négative)
    //Cas 7 : tous les articles ne peuvent pas avoir une qualité négative ni supérieure à 50 (sauf Sulfuras qui a une qualité de 80)
    //Cas pour tous tester les limite (0 et 50) pour pas avoir comportement bizarre


    #region Normal Item Tests
    [Fact]
    public void NormalItem_Quality_Never_Goes_Below_Zero()
    {
        var (app, item) = CreateAppWithSingleItem("Normal Item", 5, 0);

        app.UpdateQuality();

        Assert.Equal(0, item.Quality);
    }

    //Normal Item sellIn > 0 => quality -1
    [Theory]
    [InlineData(10, 20, 9, 19)]
    [InlineData(1, 1, 0, 0)]
    public void NormalItem_DecreasesSellInBy1_AndQualityBy1_WhenNotExpired(int sellIn, int quality, int expectedSellIn, int expectedQuality)
    {
        var (app, item) = CreateAppWithSingleItem("Normal Item", sellIn, quality);

        app.UpdateQuality();

        Assert.Equal(expectedSellIn, item.SellIn);
        Assert.Equal(expectedQuality, item.Quality);
    }

    [Theory]
    // sellIn == 0 baisse de -1, et quality devient baisse de -2
    [InlineData(0, 20, -1, 18)]
    // cas déjà périmé alors quality -2
    [InlineData(-1, 20, -2, 18)]
    // tests cas limite sellin 0 et -1
    [InlineData(0, 1, -1, 0)]
    [InlineData(-1, 0, -2, 0)]
    public void NormalItem_DecreasesSellInBy1_AndQualityBy2_WhenExpired(int sellIn, int quality, int expectedSellIn, int expectedQuality)
    {
        var (app, item) = CreateAppWithSingleItem("Normal Item", sellIn, quality);

        app.UpdateQuality();

        Assert.Equal(expectedSellIn, item.SellIn);
        Assert.Equal(expectedQuality, item.Quality);
    }
    #endregion

    #region Aged Brie Tests
    [Theory]
    // Not expired => +1
    [InlineData(2, 0, 1, 1)]
    [InlineData(5, 49, 4, 50)] // cap to 50
    [InlineData(5, 50, 4, 50)] // stays 50
    public void AgedBrie_IncreasesQuality_WhenNotExpired(int sellIn, int quality, int expectedSellIn, int expectedQuality)
    {
        var (app, item) = CreateAppWithSingleItem("Aged Brie", sellIn, quality);

        app.UpdateQuality();

        Assert.Equal(expectedSellIn, item.SellIn);
        Assert.Equal(expectedQuality, item.Quality);
        Assert.InRange(item.Quality, 0, 50);
    }

    [Theory]
    // sellIn == 0 becomes -1 => expired => +2 (capped at 50)
    [InlineData(0, 10, -1, 12)]
    [InlineData(-1, 10, -2, 12)]
    [InlineData(0, 49, -1, 50)]
    [InlineData(0, 50, -1, 50)]
    public void AgedBrie_IncreasesQualityBy2_WhenExpired(int sellIn, int quality, int expectedSellIn, int expectedQuality)
    {
        var (app, item) = CreateAppWithSingleItem("Aged Brie", sellIn, quality);

        app.UpdateQuality();

        Assert.Equal(expectedSellIn, item.SellIn);
        Assert.Equal(expectedQuality, item.Quality);
        Assert.InRange(item.Quality, 0, 50);
    }
    #endregion

    #region Sulfuras Tests
    [Theory]
    [InlineData(0, 80)]
    [InlineData(10, 80)]
    [InlineData(-5, 80)]
    public void Sulfuras(int sellIn, int quality)
    {
        var (app, item) = CreateAppWithSingleItem("Sulfuras, Hand of Ragnaros", sellIn, quality);

        app.UpdateQuality();

        Assert.Equal(sellIn, item.SellIn);
        Assert.Equal(quality, item.Quality);
        Assert.Equal(80, item.Quality);
    }
    #endregion

    #region Backstage Passes Tests
    [Theory]
    // Boundaries:
    // sellIn > 10 => +1
    [InlineData(11, 20, 10, 21)]
    [InlineData(15, 49, 14, 50)] // cap 50
    // 6..10 => +2 (sellIn==10 boundary)
    [InlineData(10, 20, 9, 22)]
    [InlineData(6, 20, 5, 22)]
    // 1..5 => +3 (sellIn==5 boundary)
    [InlineData(5, 20, 4, 23)]
    [InlineData(1, 20, 0, 23)]
    public void BackstagePasses_IncreaseQuality_WithCorrectThresholds(int sellIn, int quality, int expectedSellIn, int expectedQuality)
    {
        var (app, item) = CreateAppWithSingleItem("Backstage passes to a TAFKAL80ETC concert", sellIn, quality);

        app.UpdateQuality();

        Assert.Equal(expectedSellIn, item.SellIn);
        Assert.Equal(expectedQuality, item.Quality);
        Assert.InRange(item.Quality, 0, 50);
    }

    [Theory]
    // On expiration day (sellIn==0) it becomes -1 => drops to 0
    [InlineData(0, 20, -1, 0)]
    [InlineData(-1, 20, -2, 0)]
    [InlineData(0, 0, -1, 0)]
    public void BackstagePasses_DropToZero_AfterConcert(int sellIn, int quality, int expectedSellIn, int expectedQuality)
    {
        var (app, item) = CreateAppWithSingleItem("Backstage passes to a TAFKAL80ETC concert", sellIn, quality);

        app.UpdateQuality();

        Assert.Equal(expectedSellIn, item.SellIn);
        Assert.Equal(expectedQuality, item.Quality);
    }

    #endregion

    #region Conjured Tests
    [Theory]
    // Not expired => -2
    [InlineData(3, 10, 2, 8)]
    [InlineData(1, 1, 0, 0)] // floor
    public void Conjured_DecreasesQualityBy2_WhenNotExpired(int sellIn, int quality, int expectedSellIn, int expectedQuality)
    {
        var (app, item) = CreateAppWithSingleItem("Conjured Mana Cake", sellIn, quality);

        app.UpdateQuality();

        Assert.Equal(expectedSellIn, item.SellIn);
        Assert.Equal(expectedQuality, item.Quality);
        Assert.True(item.Quality >= 0);
    }

    [Theory]
    // sellIn == 0 becomes -1 => expired => -4
    [InlineData(0, 10, -1, 6)]
    [InlineData(-1, 10, -2, 6)]
    [InlineData(0, 3, -1, 0)] // floor
    public void Conjured_DecreasesQualityBy4_WhenExpired(int sellIn, int quality, int expectedSellIn, int expectedQuality)
    {
        var (app, item) = CreateAppWithSingleItem("Conjured Mana Cake", sellIn, quality);

        app.UpdateQuality();

        Assert.Equal(expectedSellIn, item.SellIn);
        Assert.Equal(expectedQuality, item.Quality);
        Assert.True(item.Quality >= 0);
    }

    #endregion

    //[Fact]
    //public void foo()
    //{
    //    IList<Item> Items = new List<Item> { new Item { Name = "foo", SellIn = 0, Quality = 0 } };
    //    GildedRose app = new GildedRose(Items);
    //    app.UpdateQuality();
    //    Assert.Equal("fixme", Items[0].Name);
    //}


}