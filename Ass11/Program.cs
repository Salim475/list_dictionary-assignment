void StudentAgeDictionary()
    {
        Dictionary<string, int> students = new Dictionary<string, int>
        {
            {"Ali",20},
            {"John",22},
            {"Mary",19},
            {"David",21},
            {"Sarah",23}
        };

        foreach (var s in students)
        {
            Console.WriteLine(s.Key + " - " + s.Value);
        }
    }
