using System;

class Play : IDisposable
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }

    private bool disposed;

    public Play(string title, string author, string genre, int year)
    {
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;
    }

    public void Show()
    {
        Console.WriteLine(Title + " | " + Author + " | " + Genre + " | " + Year);
    }

    public void Dispose()
    {
        if (disposed == false)
        {
            Console.WriteLine("Play disposed");
            disposed = true;
            GC.SuppressFinalize(this);
        }
    }

    ~Play()
    {
        if (disposed == false)
        {
            Console.WriteLine("Play destructor");
        }
    }
}

enum StoreType
{
    Food,
    Household,
    Clothes,
    Shoes
}

class Store : IDisposable
{
    public string Name { get; set; }
    public string Address { get; set; }
    public StoreType Type { get; set; }

    private bool disposed;

    public Store(string name, string address, StoreType type)
    {
        Name = name;
        Address = address;
        Type = type;
    }

    public void Show()
    {
        Console.WriteLine(Name + " | " + Address + " | " + Type);
    }

    public void Dispose()
    {
        if (disposed == false)
        {
            Console.WriteLine("Store disposed");
            disposed = true;
            GC.SuppressFinalize(this);
        }
    }

    ~Store()
    {
        if (disposed == false)
        {
            Console.WriteLine("Store destructor");
        }
    }
}

class Program
{
    static void CreateStore()
    {
        Store store = new Store("Shop", "Park Street 5", StoreType.Clothes);
        store.Show();
    }

    static void Main()
    {
        Play play = new Play("Hamlet", "William Shakespeare", "Tragedy", 1603);
        play.Show();
        play.Dispose();

        CreateStore();

        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
}
