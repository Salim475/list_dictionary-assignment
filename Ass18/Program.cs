 void StudentCourses()
    {
        var data = new Dictionary<string, Dictionary<string, int>>
        {
            {
                "John",
                new Dictionary<string, int>
                {
                    {"Math",80},
                    {"English",75}
                }
            }
        };

        foreach (var student in data)
        {
            Console.WriteLine(student.Key);
            foreach (var course in student.Value)
            {
                Console.WriteLine(" " + course.Key + " - " + course.Value);
            }
        }
    }