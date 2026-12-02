Console.Clear();

//Get stories
string story1 = File.ReadAllText("story1.txt");
string story2 = File.ReadAllText("story2.txt");
//Console.WriteLine(story1);

//Make dictionary
Dictionary<string, List<string>> wordsAndClasses =
    new Dictionary<string, List<string>>();

//Add first story info to dictionary
string[] words1 = story1.Split(' ');
foreach (string text in words1)
{
    if (text.Contains("::"))
    {
        //Console.WriteLine(text);
        string[] parts = text.Split("::");
        string category = parts[1];
        string word = parts[0];
        if (!wordsAndClasses.ContainsKey(category))
        {
            wordsAndClasses[category] = new List<string>();
        }
        if(!wordsAndClasses[category].Contains(word))
        {
            wordsAndClasses[category].Add(word);
        }
    }
}
//Add second story info to dictionary
string[] words2 = story2.Split(' ');
foreach (string text in words2)
{
    if (text.Contains("::"))
    {
        //Console.WriteLine(text);
        string[] parts = text.Split("::");
        string category = parts[1];
        string word = parts[0];
        if (!wordsAndClasses.ContainsKey(category))
        {
            wordsAndClasses[category] = new List<string>();
        }
        if(!wordsAndClasses[category].Contains(word))
        {
            wordsAndClasses[category].Add(word);
        }
    }
}

/*Check for all of the story info. This will write out all of the various types of words and what words fit each category.
foreach (string category in wordsAndClasses.Keys)
{
    Console.WriteLine(category + ":");

    foreach (string word in wordsAndClasses[category])
    {
        Console.WriteLine("    " + word);
    }

    Console.WriteLine();
}*/

//Create new files.
StreamWriter writer1 = new StreamWriter("generated.story1.txt");
StreamWriter writer2 = new StreamWriter("generated.story2.txt");


Random rand = new Random();

Console.WriteLine();
Console.WriteLine("First story:");
foreach (string text in words1)
{
    if (text.Contains("::"))
    {
        string[] parts = text.Split("::");
        string category = parts[1];
        List<string> wordsInCategory = wordsAndClasses[category];
        int randomIndex = rand.Next(wordsInCategory.Count);
        string newWord = wordsInCategory[randomIndex];
        writer1.Write($"{newWord} ");
        Console.Write($"{newWord} ");
    }
    else 
    {
        Console.Write($"{text} ");
        writer1.Write($"{text} ");
    }
}
writer1.Close();

Console.WriteLine();
Console.WriteLine();
Console.WriteLine("Second story:");
Console.WriteLine();
foreach (string text in words2)
{
    if (text.Contains("::"))
    {
        string[] parts = text.Split("::");
        string category = parts[1];
        List<string> wordsInCategory = wordsAndClasses[category];
        int randomIndex = rand.Next(wordsInCategory.Count);
        string newWord = wordsInCategory[randomIndex];
        Console.Write($"{newWord} ");
        writer2.Write($"{newWord} ");
    }
    else 
    {
        Console.Write($"{text} ");
        writer2.Write($"{text} ");
    }
}
writer2.Close();