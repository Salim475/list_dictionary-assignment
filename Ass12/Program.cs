void CountryCapital()
    {
        Dictionary<string, string> data = new Dictionary<string, string>
        {
            {"Nigeria","Abuja"},
            {"France","Paris"},
            {"Japan","Tokyo"},
            {"Canada","Ottawa"},
            {"Brazil","Brasilia"}
        };

        foreach (var item in data)
        {
            Console.WriteLine("Country: " + item.Key + " - Capital: " + item.Value);
        }
    }