 void WordCounter()
    {
        Console.Write("Enter sentence: ");
        string sentence = Console.ReadLine().ToLower();

        string[] words = sentence.Split(' ');

        Dictionary<string, int> count = new Dictionary<string, int>();

        foreach (var word in words)
        {
            if (count.ContainsKey(word))
                count[word]++;
            else
                count[word] = 1;
        }

        foreach (var item in count)
        {
            Console.WriteLine(item.Key + " : " + item.Value);
        }
    }
