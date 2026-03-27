 void SortCountries()
    {
        List<string> countries = new List<string>
        {
            "Nigeria","Canada","Brazil","India","France",
            "Germany","Japan","Kenya","USA","China"
        };

        countries.Sort();

        foreach (var country in countries)
        {
            Console.WriteLine(country);
        }
    }