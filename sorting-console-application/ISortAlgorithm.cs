namespace sorting_console_application;

public interface ISortAlgorithm
{
    void Sort(int[] array, IProgress<int>? progress = null);
    string Name { get; }
}