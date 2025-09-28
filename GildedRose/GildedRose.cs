using System;
using System.Collections.Generic;

namespace GildedRose;

public class GildedRose
{
    private const int MaxQuality = 50;
    private const int MinQuality = 0;
    private const int ConcertTicketMediumThreshold = 11;
    private const int ConcertTicketHighThreshold = 6;

    private static readonly Dictionary<string, Action<Item>> ItemProcessors = new()
    {
        { "Aged Cheddar", ProcessAgedCheddar },
        { "Concert Tickets", ProcessConcertTickets },
        { "Raw Milk", ProcessRawMilk }
    };

    public void ProcessEndOfDay(IList<Item> items)
    {
        foreach (var item in items)
        {
            if (item.Name == "Hammer") 
                continue;
                
            if (ItemProcessors.TryGetValue(item.Name, out var processor))
                processor(item);
            else
                ProcessNormalItem(item);
        }
    }

    private static void AdjustQuality(Item item, int change)
    {
        item.Quality = Math.Clamp(item.Quality + change, MinQuality, MaxQuality);
    }

    private static void ProcessNormalItem(Item item)
    {
        item.DaysRemaining--;
        var qualityChange = item.DaysRemaining < 0 ? -2 : -1;
        AdjustQuality(item, qualityChange);
    }

    private static void ProcessAgedCheddar(Item item)
    {
        AdjustQuality(item, 1);
        item.DaysRemaining--;
        
        if (item.DaysRemaining < 0)
            AdjustQuality(item, 1);
    }

    private static void ProcessConcertTickets(Item item)
    {
        var qualityIncrease = item.DaysRemaining switch
        {
            >= ConcertTicketMediumThreshold => 1,
            >= ConcertTicketHighThreshold => 2,
            >= 0 => 3,
            _ => 0
        };
        
        AdjustQuality(item, qualityIncrease);
        item.DaysRemaining--;
        
        if (item.DaysRemaining < 0)
            item.Quality = MinQuality;
    }

    private static void ProcessRawMilk(Item item)
    {
        item.DaysRemaining--;
        var qualityChange = item.DaysRemaining <= 0 ? -4 : -2;
        AdjustQuality(item, qualityChange);
    }
}