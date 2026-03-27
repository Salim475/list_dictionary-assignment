 void AddressSystem()
    {
        var data = new Dictionary<string, Dictionary<string, List<string>>>
        {
            {
                "Nigeria",
                new Dictionary<string, List<string>>
                {
                    {"Lagos", new List<string>{"Ikeja","Lekki"}},
                    {"Oyo", new List<string>{"Ibadan","Ogbomosho"}}
                }
            }
        };

        foreach (var country in data)
        {
            Console.WriteLine(country.Key);
            foreach (var state in country.Value)
            {
                Console.WriteLine(" " + state.Key);
                foreach (var city in state.Value)
                {
                    Console.WriteLine("  - " + city);
                }
            }
        }
    }
