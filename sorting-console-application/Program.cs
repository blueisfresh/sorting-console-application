using System.Diagnostics;
using Newtonsoft.Json;

namespace sorting_console_application;

class Program
{
    static void Main(string[] args)
    {
        string filePath = String.Empty;
        string algorithm = String.Empty;

        if (args.Length < 1)
        {
            Console.WriteLine("Usage: dotnet run -- <file.json> [quicksort|mergesort]");
            return;
        }

        filePath = args[0]; // get the FilePath
        // if the sort type is specified - use it, instead quicksort 
        algorithm = args.Length > 1 ? args[1].ToLower() : "quicksort";

        // Load data
        var itemsList = LoadJson(filePath);
        int[] itemsArray = itemsList.ToArray();

        Console.WriteLine($"File: {Path.GetFileName(filePath)}");
        Console.WriteLine($"Loaded {itemsList.Count} items.");
        Console.WriteLine($"Using {algorithm}...");

        // Estimate total work (n log n)
        int estimatedSteps = algorithm switch
        {
            "bubblesort" => itemsArray.Length * itemsArray.Length, // O(n^2)
            _ => (int)(itemsArray.Length * Math.Log2(itemsArray.Length))
        };

        // Setup the progress bar + progress reporter
        var bar = new ProgressBar(estimatedSteps);
        var progress = new Progress<int>(bar.Report);

        // Depending what the algorithm Variable is, calls the sort method when sorter is being called
        ISortAlgorithm sorter = algorithm switch
        {
            "mergesort" => new MergeSort(),
            "quicksort" => new QuickSort(),
            "bubblesort" => new BubbleSort(),
            _ => new QuickSort() // default
        };

        // Run
        var sw = Stopwatch.StartNew();
        sorter.Sort(itemsArray, progress);
        sw.Stop();

        // progress bar final update
        bar.Finish();

        Console.WriteLine($"Sorting completed in {sw.Elapsed.TotalSeconds:F3} seconds");
        Console.WriteLine(VerifySort(itemsArray)
            ? "Array is sorted ✅"
            : "Array is NOT sorted ❌");
    }

    // Load Json into List Array
    static List<int> LoadJson(string filePath)
    {
        List<int> items = new();
        using (StreamReader input = new StreamReader(filePath))
        {
            string json = input.ReadToEnd();
            return JsonConvert.DeserializeObject<List<int>>(json);
        }
    }

    static bool VerifySort(int[] items)
    {
        for (int i = 1; i < items.Length; i++)
        {
            if (items[i - 1] > items[i])
            {
                return false;
            }
        }

        return true;
    }
}