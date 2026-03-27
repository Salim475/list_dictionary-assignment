void RemoveDuplicates()
    {
        List<string> names = new List<string> { "Ali", "John", "Ali", "Mary", "John" };

        var unique = names.Distinct();

        foreach (var name in unique)
        {
            Console.WriteLine(name);
        }
    }
