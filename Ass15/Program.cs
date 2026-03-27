 void StudentGrades()
    {
        Dictionary<string, int> grades = new Dictionary<string, int>
        {
            {"Ali",65},
            {"John",80},
            {"Mary",90},
            {"David",55}
        };

        foreach (var g in grades)
        {
            if (g.Value > 70)
                Console.WriteLine(g.Key + " - " + g.Value);
        }
    }
