void StateTowns()
    {
        Dictionary<string, List<string>> data = new Dictionary<string, List<string>>
        {
            {"Lagos", new List<string>{"Ikeja","Lekki","Epe"}},
            {"Oyo", new List<string>{"Ibadan","Ogbomosho"}}
        };

        foreach (var state in data)
        {
            Console.WriteLine(state.Key);
            foreach (var town in state.Value)
            {
                Console.WriteLine(" - " + town);
            }
        }
    }