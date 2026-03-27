void EvenNumbersList()
    {
        List<int> numbers = Enumerable.Range(1, 50).ToList();

        foreach (var num in numbers)
        {
            if (num % 2 == 0)
                Console.WriteLine(num);
        }
    }
