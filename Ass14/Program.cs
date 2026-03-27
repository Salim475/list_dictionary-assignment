void ProductPrice()
    {
        Dictionary<string, double> products = new Dictionary<string, double>
        {
            {"Laptop",500},
            {"Phone",300},
            {"Tablet",200},
            {"TV",700},
            {"Headset",50}
        };

        foreach (var p in products)
        {
            Console.WriteLine(p.Key + " - $" + p.Value);
        }
    }