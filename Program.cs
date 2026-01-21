using System;
using System.Diagnostics;

class Program
{
    static void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    static void BubbleSort(int[] list)
    {
        int n = list.Length;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (list[j] > list[j + 1])
                {
                    Swap(ref list[j], ref list[j + 1]);
                }
            }
        }
    }

    static void InsertionSort(int[] list)
    {
        int n = list.Length;

        for (int i = 1; i < n; i++)
        {
            int ny = list[i];
            int j = i - 1;

            while (j >= 0 && list[j] > ny)
            {
                list[j + 1] = list[j];
                j--;
            }

            list[j + 1] = ny;
        }
    }

    static void SkrivUtLista(int[] lista, string text)
    {
        Console.Write(text + ": ");
        for (int i = 0; i < lista.Length; i++)
        {
            Console.Write(lista[i] + " ");
        }
        Console.WriteLine();
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Sortering - Programmering 1\n");

        int[] v = { 9, 7, 4, 3 };
        SkrivUtLista(v, "Före swap");

        Swap(ref v[1], ref v[2]);

        SkrivUtLista(v, "Efter swap");
        Console.WriteLine();

        int[] demo = { 8, 6, 2, 3, 1 };
        SkrivUtLista(demo, "Start");

        int n = demo.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (demo[j] > demo[j + 1])
                {
                    Swap(ref demo[j], ref demo[j + 1]);
                }
            }
        }

        SkrivUtLista(demo, "Efter BubbleSort");
        Console.WriteLine();

        int[] storlekar = { 10, 100, 1000, 10000 };
        Random slump = new Random();

        foreach (int storlek in storlekar)
        {
            int[] tal = new int[storlek];
            for (int i = 0; i < storlek; i++)
            {
                tal[i] = slump.Next(1, 1000001);
            }

            Console.WriteLine("Antal tal: " + storlek);

            int[] kopia1 = (int[])tal.Clone();
            Stopwatch t1 = Stopwatch.StartNew();
            BubbleSort(kopia1);
            t1.Stop();
            Console.WriteLine("BubbleSort: " + t1.Elapsed.TotalMilliseconds + " ms");

            int[] kopia2 = (int[])tal.Clone();
            Stopwatch t2 = Stopwatch.StartNew();
            InsertionSort(kopia2);
            t2.Stop();
            Console.WriteLine("InsertionSort: " + t2.Elapsed.TotalMilliseconds + " ms");

            Console.WriteLine();
        }

        Console.WriteLine("Klar");
        Console.ReadKey();
    }
}
