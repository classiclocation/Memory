using System;

class Play
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }

    public Play(string title, string author, string genre, int year)
    {
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;
    }

    public void Show()
    {
        Console.WriteLine("Title: " + Title);
        Console.WriteLine("Author: " + Author);
        Console.WriteLine("Genre: " + Genre);
        Console.WriteLine("Year: " + Year);
    }

    ~Play()
    {
        Console.WriteLine("Play deleted: " + Title);
    }
}

class Program
{
    static void CreatePlay()
    {
        Play play = new Play("Hamlet", "William Shakespeare", "Tragedy", 1603);
        play.Show();
    }

    static void Main()
    {
        CreatePlay();

        GC.Collect();
        GC.WaitForPendingFinalizers();

        Console.WriteLine("GC finished");
    }
}
