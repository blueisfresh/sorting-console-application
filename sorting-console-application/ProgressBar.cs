namespace sorting_console_application;

public static class ProgressBar
{
    // Porgress Bar
    public static long steps = 0;
    public static long totalSteps = 1;
    
    public static void DrawProgressBar(int progress, int total, int barSize = 50)
    {
        double pct = (double)progress / total;
        int filled = (int)(pct * barSize);
        string bar = new string('#', filled) + new string('-', barSize - filled);

        Console.CursorLeft = 0; // overwrite same line
        Console.Write($"[{bar}] {pct:P0}");
    }
}