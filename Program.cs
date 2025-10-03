// BubbleSort class definition
public static class BubbleSort
{
    public static int[] Sort(int[] array)
    {
        int[] arr = (int[])array.Clone();
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                // Alteração aqui para ordenar de forma decrescente
                if (arr[j] < arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
        return arr;
    }
}