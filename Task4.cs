using System;

class MemoryAllocator : IDisposable
{
    private object[] data;
    private bool disposed;

    public void Allocate(int size)
    {
        System.Diagnostics.Stopwatch timer =
            System.Diagnostics.Stopwatch.StartNew();

        data = new object[size];

        for (int i = 0; i < size; i++)
        {
            data[i] = new int[1];
        }

        timer.Stop();
        Console.WriteLine("Allocate: " + timer.ElapsedMilliseconds + " ms");
    }

    public object GetFirstObject()
    {
        return data[0];
    }

    public void UseMemory(string name)
    {
        System.Diagnostics.Stopwatch timer =
            System.Diagnostics.Stopwatch.StartNew();
        int count = 0;

        for (int i = 0; i < data.Length; i++)
        {
            if (data[i] != null)
            {
                count++;
            }
        }

        timer.Stop();
        Console.WriteLine(name + ": " + timer.ElapsedMilliseconds + " ms");
    }

    public void CreateGarbage(int count)
    {
        System.Diagnostics.Stopwatch timer =
            System.Diagnostics.Stopwatch.StartNew();
        object[] temporary = new object[count];

        for (int i = 0; i < count; i++)
        {
            temporary[i] = new int[10];
        }

        timer.Stop();
        Console.WriteLine("Garbage: " + timer.ElapsedMilliseconds + " ms");
    }

    public void Dispose()
    {
        if (disposed == false)
        {
            data = null;
            disposed = true;
            Console.WriteLine("Disposed");
            GC.SuppressFinalize(this);
        }
    }

    ~MemoryAllocator()
    {
        data = null;
        Console.WriteLine("Destructor");
    }
}

class Program
{
    static void Test(int size)
    {
        Console.WriteLine("\nSize: " + size);

        MemoryAllocator allocator = new MemoryAllocator();
        allocator.Allocate(size);

        object testObject = allocator.GetFirstObject();
        Console.WriteLine("Gen before: " + GC.GetGeneration(testObject));

        allocator.UseMemory("Use before GC");
        allocator.CreateGarbage(size / 2);

        System.Diagnostics.Stopwatch gcTimer =
            System.Diagnostics.Stopwatch.StartNew();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        gcTimer.Stop();

        Console.WriteLine("GC time: " + gcTimer.ElapsedMilliseconds + " ms");
        Console.WriteLine("Gen after: " + GC.GetGeneration(testObject));
        allocator.UseMemory("Use after GC");

        allocator.Dispose();
    }

    static void CreateWithoutDispose()
    {
        MemoryAllocator allocator = new MemoryAllocator();
        allocator.Allocate(1000);
    }

    static void Main()
    {
        Test(10000);
        Test(100000);
        Test(1000000);

        Console.WriteLine("\nDestructor test:");
        CreateWithoutDispose();
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
}
