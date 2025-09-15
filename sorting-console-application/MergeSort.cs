namespace sorting_console_application;

public class MergeSort : ISortAlgorithm
{
    public string Name => "MergeSort";
    
    public void Sort(int[] arr)
    {
        if (arr.Length <= 1) return;

        MergeSortRecursive(arr, 0, arr.Length - 1);
    }

    public void MergeSortRecursive(int[] arr, int left, int right)
    {
        if (left >= right) return; // single element

        int mid = (left + right) / 2;

        // sort both halves
        MergeSortRecursive(arr, left, mid);
        MergeSortRecursive(arr, mid + 1, right);

        // merge sorted halves
        Merge(arr, left, mid, right);
    }

    public void Merge(int[] arr, int left, int mid, int right)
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
            {
                arr[k++] = leftArr[i++];
            }
            else
            {
                arr[k++] = rightArr[j++];
            }
        }

        while (i < n1) arr[k++] = leftArr[i++];
        while (j < n2) arr[k++] = rightArr[j++];
    }
}