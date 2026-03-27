void StateTownLG()
    {
        var data = new Dictionary<string, Dictionary<string, List<string>>>
        {
            {
                "Oyo",
                new Dictionary<string, List<string>>
                {
                    {"Ibadan", new List<string>{"Ibadan North","Ibadan South-West"}},
                    {"Ogbomosho", new List<string>{"Ogbomosho North","Ogbomosho South"}}
                }
            }
        };

        foreach (var state in data)
        {
            Console.WriteLine(state.Key);
            foreach (var town in state.Value)
            {
                Console.WriteLine(" " + town.Key);
                foreach (var lg in town.Value)
                {
                    Console.WriteLine("  - " + lg);
                }
            }
        }
    }
