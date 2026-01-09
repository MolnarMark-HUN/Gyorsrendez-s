namespace Gyorsrendezés
{
    class Program
    {
        static void Main()
        {
            int[] t = { 5, 2, 9, 1, 3 };

            QuickSort(t, 0, t.Length - 1);

            foreach (int x in t)
                Console.Write(x + " ");
        }

        static void QuickSort(int[] t, int bal, int jobb)
        {
            if (bal >= jobb) return;

            int pivot = t[(bal + jobb) / 2];
            int i = bal, j = jobb;

            while (i <= j)
            {
                while (t[i] < pivot) i++;
                while (t[j] > pivot) j--;

                if (i <= j)
                {
                    int tmp = t[i];
                    t[i] = t[j];
                    t[j] = tmp;
                    i++;
                    j--;
                }
            }

            QuickSort(t, bal, j);
            QuickSort(t, i, jobb);
        }
    }
}
