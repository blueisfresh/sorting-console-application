namespace sorting_console_application;

public class QuickSort : ISortAlgorithm
{
    public string Name => "QuickSort";

    public void Sort(int[] itemsArray)
    {
        if (itemsArray.Length <= 2)
            ShortSort(itemsArray);
        else
            QuickSortHelp(itemsArray, 0, itemsArray.Length - 1);
    }

    public void ShortSort(int[] arr)
    {
        // nothing to do for empty or single-element arrays
        if (arr.Length < 2) return;

        // swap if out of order
        if (arr[0] > arr[1])
        {
            int temp = arr[0];
            arr[0] = arr[1];
            arr[1] = temp;
        }
    }

    public void QuickSortHelp(int[] arr, int left, int right)
    {
        if (left < right)
        {
            int pivotIndex = Partition(arr, left, right);

            QuickSortHelp(arr, left, pivotIndex);
            QuickSortHelp(arr, pivotIndex + 1, right);
        }
    }

    private int Partition(int[] arr, int left, int right)
    {
        int pivot = arr[(left + right) / 2];
        while (true)
        {
            while (arr[left] < pivot) left++;
            while (arr[right] > pivot) right--;

            if (left >= right) return right;

            // swap
            int temp = arr[left];
            arr[left] = arr[right];
            arr[right] = temp;

            left++;
            right--;
        }
    }
}