using System;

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
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Address: " + Address);
        Console.WriteLine("Type: " + Type);
    }

    public void Dispose()
    {
        if (disposed == false)
        {
            Console.WriteLine("Store disposed");
            disposed = true;
        }
    }
}

class Program
{
    static void Main()
    {
        Store store = new Store("Market", "Main Street 10", StoreType.Food);

        store.Show();
        store.Dispose();
    }
}
