namespace sorting_console_application;

public interface ISortAlgorithm
{
    void Sort(int[] array);
    string Name { get; }
}