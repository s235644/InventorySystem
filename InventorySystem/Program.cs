using System;


// Laver varer der fx kan købes til bygge materialer, altså ikke madvarer.
var steelSheet = new BulkItem { Name = "Steel Sheet", PricePerUnit = 150m, MeasurementUnit = "kg" };
var bolt = new UnitItem { Name = "Bolt", PricePerUnit = 5m, Weight = 0.02 };
var screw = new UnitItem { Name = "Screw", PricePerUnit = 2m, Weight = 0.01 };

// Ordren bliver lavet, derfor new order, tidspunktet er nu, og der bliver bestilt 100 bolt og 25 steelsheets på den første odre
var order1 = new Order
{
    Time = DateTime.Now,
    OrderLines = new List<OrderLine>
    {
        new OrderLine { Item = bolt, Quantity = 100 },
        new OrderLine { Item = steelSheet, Quantity = 25 }
    }
};

var order2 = new Order
{
    Time = DateTime.Now,
    OrderLines = new List<OrderLine>
    {
        new OrderLine { Item = screw, Quantity = 200 },
        new OrderLine { Item = steelSheet, Quantity = 10 }
    }
};

// der laves en order book, da der er 2 oordre der skal blive sendt i række følge af hvem der bestilte først, først var det order1 og herefter order 2.
var book = new OrderBook
{
    QueuedOrders = new List<Order> { order1, order2 },
    ProcessedOrders = new List<Order>()
};

// tager fra " QueuedOrders " altså køen og sletter fra "ProcessedOrders" da den er blevet behandlet, herefter viser den det totale beløb i kr er tjent som er Total revenue.
book.ProcessNextOrder();
Console.WriteLine($"Processed orders: {book.ProcessedOrders.Count}");
Console.WriteLine($"Total revenue: {book.TotalRevenue()} kr");

//man kunne fx fortælle at der ikke var mange på lager, det her er rent information om produktet i databasen
public class Item
{
    public string Name;
    public decimal PricePerUnit;

    public string LookupItemDatabase()
    {
        return "Steel Sheet is low in stock by now";
    }
}

public class BulkItem : Item
{
    public string MeasurementUnit;  // giver af sig selv, varer målt
}

public class UnitItem : Item
{
    public double Weight;           // opgivet målenhed i vægt i fx kg
}

//bliver gemt hvilke varer der bliver sendt, item fortæller om hvilken bestemt specifik varer og quantity er hvor mange af den bestemte vare. 

public class OrderLine
{
    public Item Item;
    public double Quantity;
}
// Gemmer tidspunktet for, hvornår ordren blev lavet og hermed giver en samlet pris på hvor meget det koster i alt for kunden
public class Order
{
    public DateTime Time;
    public List<OrderLine> OrderLines;

    public decimal TotalPrice()
    {
        return OrderLines.Sum(l => (decimal)l.Quantity * l.Item.PricePerUnit);
    }
}


// QueuedOrders er for varer der ikke er blevet behandlet endnu i modsætning til processedOrders som er en liste over ordrer som allerede er behandlet
public class OrderBook
{
    public List<Order> QueuedOrders;
    public List<Order> ProcessedOrders;
    
    // Systemet tager den første ordre i køen og flutter den til færdige ordrer og tæller ikke "QueuedOrders" med.

    public void ProcessNextOrder()
    {
        if (QueuedOrders.Count == 0) return;

        var next = QueuedOrders[0];
        QueuedOrders.RemoveAt(0);
        ProcessedOrders.Add(next);
    }
// Her lægges alle priserne sammen fra de færdigbehandlede ordrer altså summen af "ProcessedOrders" og fortæller hvor meget man har tjent på det
    public decimal TotalRevenue()
    {
        return ProcessedOrders.Sum(o => o.TotalPrice());
    }
}
