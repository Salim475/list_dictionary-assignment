void CompanyDepartments()
    {
        var data = new Dictionary<string, List<string>>
        {
            {"IT", new List<string>{"Ahmed","John"}},
            {"HR", new List<string>{"Mary","Susan"}}
        };

        foreach (var dept in data)
        {
            Console.WriteLine(dept.Key);
            foreach (var emp in dept.Value)
            {
                Console.WriteLine(" - " + emp);
            }
        }
    }