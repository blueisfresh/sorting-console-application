using System.Diagnostics;
using Newtonsoft.Json;

namespace sorting_console_application;

class Program
{

    static void Main(string[] args)
    {
        string filePath = String.Empty;
        string algorithm = String.Empty;
        List<int> itemsList = new List<int>();
        
        if (args.Length < 1)
        {
            Console.WriteLine("Usage: dotnet run -- <file.json> [quicksort|mergesort]");
            return;
        }

        filePath = args[0]; // get the FilePath
        // if the sort type is specified - use it, instead quicksort 
        algorithm = args.Length > 1 ? args[1].ToLower() : "quicksort";

        itemsList = LoadJson(filePath);

        // turn itemsList into itemsArray
        int[] itemsArray = itemsList.ToArray();
        
        // calculate the necessary steps
        ProgressBar.totalSteps = (long)(itemsArray.Length * Math.Log2(itemsArray.Length));
        ProgressBar.steps = 0;
        
        // steps++;
        // if (steps % 1000 == 0) // don't update too often (expensive)
        //     DrawProgressBar((int)steps, (int)totalSteps);

        Console.WriteLine($"File: {Path.GetFileName(filePath)}");
        Console.WriteLine($"Loaded {itemsList.Count} items.");
        Console.WriteLine($"Using {algorithm}...");
        
        ProgressBar.DrawProgressBar((int)ProgressBar.totalSteps, (int)ProgressBar.totalSteps);
        Console.WriteLine(); // move to next line

        // Depending what the algorithm Variable is, calls the sort method when sorter is being called
        ISortAlgorithm sorter = algorithm switch
        {
            "mergesort" => new MergeSort(),
            "quicksort" => new QuickSort(),
            _ => new QuickSort() // default
        };

        var sw = Stopwatch.StartNew();
        sorter.Sort(itemsArray);
        sw.Stop();

        Console.WriteLine($"Sorting completed in {sw.Elapsed.TotalSeconds:F3} seconds");

        Console.WriteLine(VerifySort(itemsArray)
            ? "Array is sorted ✅"
            : "Array is NOT sorted ❌");
    }

    delegate void SortAlgorithm(int[] items);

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