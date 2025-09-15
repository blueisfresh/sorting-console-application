namespace sorting_console_application;

public class BubbleSort : ISortAlgorithm
{
    public string Name => "BubbleSort";

    private int _stepCounter = 0;

    private void MaybeReport(IProgress<int>? progress)
    {
        _stepCounter++;
        if (_stepCounter % 500 == 0) // throttle updates
            progress?.Report(500);
    }

    public void Sort(int[] arr, IProgress<int>? progress = null)
    {
        int n = arr.Length;
        if (n <= 1) return;

        bool swapped;
        for (int i = 0; i < n - 1; i++)
        {
            swapped = false;
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    // swap
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                    swapped = true;
                }

                // Report comparison step
                MaybeReport(progress);
            }

            // If no two elements got swapped → array is sorted
            if (!swapped) break;
        }
    }
}