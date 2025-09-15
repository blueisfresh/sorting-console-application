namespace sorting_console_application;

public class ProgressBar
{
    private readonly int total;
    private int current;
    private int lastPercent = -1;
    
    public ProgressBar(int total)
    {
        this.total = total;
    }

    public void Report(int stepIncrement)
    {
        current += stepIncrement;

        if (current > total) current = total; // cap at total

        int percent = (int)((double)current / total * 100);

        if (percent > 100) percent = 100;

        if (percent != lastPercent)
        {
            lastPercent = percent;
            DrawBar(percent);
        }
    }

    private void DrawBar(int percent, int barSize = 50)
    {
        int filled = (int)(percent / 100.0 * barSize);
        string bar = new string('#', filled) + new string('-', barSize - filled);

        Console.CursorLeft = 0;
        Console.Write($"[{bar}] {percent,3}%");
    }

    public void Finish()
    {
        DrawBar(100);
        Console.WriteLine(); // push to next line cleanly
    }
}