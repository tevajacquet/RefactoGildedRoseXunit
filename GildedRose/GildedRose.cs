using System;
using System.Collections.Generic;

namespace GildedRoseKata;

public class GildedRose
{
    public const string AgedBrie = "Aged Brie";
    public const string BackStage = "Backstage passes to a TAFKAL80ETC concert";
    public const string Sulfuras = "Sulfuras, Hand of Ragnaros";
    public const string Conjured = "Conjured Mana Cake";

    private const int MaxQuality = 50;
    private const int MinQuality = 0;
    //private const int SulfurasQuality = 80;

    IList<Item> Items;

    public GildedRose(IList<Item> Items)
    {
        this.Items = Items;
    }

    public void UpdateQuality()
    {
        foreach (var item in Items)
        {
            switch (item.Name)
            {
                case Sulfuras:
                    // Sulfuras ne change jamais
                    //if (item.Quality != 80) item.Quality = 80;
                    break;

                case AgedBrie:
                    UpdateAgedBrie(item);
                    break;

                case BackStage:
                    UpdateBackstage(item);
                    break;

                case Conjured:
                    UpdateConjured(item);
                    break;

                default:
                    UpdateNormalItem(item);
                    break;
            }
        }
    }

    //Logique : baisse la qualité de 1 chaque jour, et de 2 après la date de péremption
    private void UpdateNormalItem(Item item)
    {
        DecreaseQuality(item, 1);

        item.SellIn--;

        if (item.SellIn < 0)
        {
            DecreaseQuality(item, 1);
        }
    }

    //Logique : augmente la qualité de 1 chaque jour, et de 2 après la date de péremption
    private void UpdateAgedBrie(Item item)
    {
        IncreaseQuality(item, 1);

        item.SellIn--;

        if (item.SellIn < 0)
        {
            IncreaseQuality(item, 1);
        }
    }

    //Logique : augmente la qualité de 1 chaque jour, de 2 quand il reste 10 jours ou moins, de 3 quand il reste 5 jours ou moins, et tombe à 0 après la date de péremption
    private void UpdateBackstage(Item item)
    {
        IncreaseQuality(item, 1);

        if (item.SellIn <= 10)
            IncreaseQuality(item, 1);

        if (item.SellIn <= 5)
            IncreaseQuality(item, 1);

        item.SellIn--;

        if (item.SellIn < 0)
        {
            item.Quality = 0;
        }
    }

    //Logique : baisse la qualité de 2 chaque jour, et de 4 après la date de péremption
    private void UpdateConjured(Item item)
    {
        DecreaseQuality(item, 2);
        item.SellIn--;
        if (item.SellIn < 0)
        {
            DecreaseQuality(item, 2);
        }
    }

    //Logique : augmente la qualité jusqu'au max : MaxQuality (50)
    private void IncreaseQuality(Item item, int amount)
    {
        item.Quality = Math.Min(MaxQuality, item.Quality + amount);
    }

    //Logique : baisse la qualité jusqu'au min : MinQuality (0)
    private void DecreaseQuality(Item item, int amount)
    {
        item.Quality = Math.Max(MinQuality, item.Quality - amount);
    }

    [Obsolete("Ancien code à ne plus utiliser : logique inverser + trop de if imbriqué + difficile à maintenir")]
    public void UpdateQualityOld()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            if (Items[i].Name != "Aged Brie" && Items[i].Name != "Backstage passes to a TAFKAL80ETC concert")
            {
                if (Items[i].Quality > 0)
                {
                    if (Items[i].Name != "Sulfuras, Hand of Ragnaros")
                    {
                        Items[i].Quality = Items[i].Quality - 1;
                    }
                }
            }
            else
            {
                if (Items[i].Quality < 50)
                {
                    Items[i].Quality = Items[i].Quality + 1;

                    if (Items[i].Name == "Backstage passes to a TAFKAL80ETC concert")
                    {
                        if (Items[i].SellIn < 11)
                        {
                            if (Items[i].Quality < 50)
                            {
                                Items[i].Quality = Items[i].Quality + 1;
                            }
                        }

                        if (Items[i].SellIn < 6)
                        {
                            if (Items[i].Quality < 50)
                            {
                                Items[i].Quality = Items[i].Quality + 1;
                            }
                        }
                    }
                }
            }

            if (Items[i].Name != "Sulfuras, Hand of Ragnaros")
            {
                Items[i].SellIn = Items[i].SellIn - 1;
            }

            if (Items[i].SellIn < 0)
            {
                if (Items[i].Name != "Aged Brie")
                {
                    if (Items[i].Name != "Backstage passes to a TAFKAL80ETC concert")
                    {
                        if (Items[i].Quality > 0)
                        {
                            if (Items[i].Name != "Sulfuras, Hand of Ragnaros")
                            {
                                Items[i].Quality = Items[i].Quality - 1;
                            }
                        }
                    }
                    else
                    {
                        Items[i].Quality = Items[i].Quality - Items[i].Quality;
                    }
                }
                else
                {
                    if (Items[i].Quality < 50)
                    {
                        Items[i].Quality = Items[i].Quality + 1;
                    }
                }
            }
        }
    }
}