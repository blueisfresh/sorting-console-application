namespace sorting_console_application;

public class QuickSort : ISortAlgorithm
{
    public string Name => "QuickSort";

    private int _stepCounter = 0;

    private void MaybeReport(IProgress<int>? progress)
    {
        _stepCounter++;
        if (_stepCounter % 500 == 0)
            progress?.Report(500);
    }

    public void Sort(int[] itemsArray, IProgress<int>? progress = null)
    {
        if (itemsArray.Length <= 2)
            ShortSort(itemsArray);
        else
            QuickSortHelp(itemsArray, 0, itemsArray.Length - 1, progress);
    }

    private void ShortSort(int[] arr)
    {
        if (arr.Length < 2) return;
        if (arr[0] > arr[1])
        {
            int tmp = arr[0];
            arr[0] = arr[1];
            arr[1] = tmp;
        }
    }

    private void QuickSortHelp(int[] arr, int left, int right, IProgress<int>? progress)
    {
        if (left < right)
        {
            int pivotIndex = Partition(arr, left, right, progress);

            QuickSortHelp(arr, left, pivotIndex, progress);
            QuickSortHelp(arr, pivotIndex + 1, right, progress);
        }
    }

    private int Partition(int[] arr, int left, int right, IProgress<int>? progress)
    {
        int pivot = arr[(left + right) / 2];
        while (true)
        {
            while (arr[left] < pivot)
            {
                left++;
                MaybeReport(progress);
            }

            while (arr[right] > pivot)
            {
                right--;
                MaybeReport(progress);
            }

            if (left >= right) return right;

            // swap
            int temp = arr[left];
            arr[left] = arr[right];
            arr[right] = temp;

            left++;
            right--;
            MaybeReport(progress);
        }
    }
}