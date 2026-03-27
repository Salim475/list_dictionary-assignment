void StudentNamesList()
    {
        List<string> names = new List<string>
        {
            "Ali","John","Mary","David","Sarah",
            "James","Linda","Michael","Aisha","Peter"
        };

        foreach (var name in names)
        {
            Console.WriteLine(name);
        }
    }