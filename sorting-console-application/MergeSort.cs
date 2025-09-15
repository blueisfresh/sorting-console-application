namespace sorting_console_application;

public class MergeSort : ISortAlgorithm
{
    public string Name => "MergeSort";

    private int _stepCounter = 0;

    private void MaybeReport(IProgress<int>? progress)
    {
        _stepCounter++;
        if (_stepCounter % 500 == 0)   // only update every 500 steps
            progress?.Report(500);
    }

    public void Sort(int[] arr, IProgress<int>? progress = null)
    {
        if (arr.Length <= 1) return;

        MergeSortRecursive(arr, 0, arr.Length - 1, progress);
    }

    private void MergeSortRecursive(int[] arr, int left, int right, IProgress<int>? progress)
    {
        if (left >= right) return;

        int mid = (left + right) / 2;

        MergeSortRecursive(arr, left, mid, progress);
        MergeSortRecursive(arr, mid + 1, right, progress);

        Merge(arr, left, mid, right, progress);
    }

    private void Merge(int[] arr, int left, int mid, int right, IProgress<int>? progress)
    {
        int n1 = mid - left + 1;
        int n2 = right - mid;

        int[] leftArr = new int[n1];
        int[] rightArr = new int[n2];

        Array.Copy(arr, left, leftArr, 0, n1);
        Array.Copy(arr, mid + 1, rightArr, 0, n2);

        int i = 0, j = 0, k = left;

        while (i < n1 && j < n2)
        {
            if (leftArr[i] <= rightArr[j])
                arr[k++] = leftArr[i++];
            else
                arr[k++] = rightArr[j++];

            MaybeReport(progress);   // call throttled reporting
        }

        while (i < n1)
        {
            arr[k++] = leftArr[i++];
            MaybeReport(progress);
        }

        while (j < n2)
        {
            arr[k++] = rightArr[j++];
            MaybeReport(progress);
        }
    }
}