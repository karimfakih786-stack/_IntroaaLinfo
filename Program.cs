namespace _IntroaaLinfo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] original = rrandom(100);

           

            PrintArray(original);


            Console.WriteLine( );
            Console.WriteLine( );

            DateTime start = DateTime.Now;


            Console.WriteLine();

            Console.WriteLine("Bubble sort : ");

            PrintArray(Bubblesort(original));

            DateTime end = DateTime.Now;


            TimeSpan timetaken = end - start;

            Console.WriteLine();


            Console.WriteLine("Time taken for bubble sort : " + timetaken.TotalMilliseconds + " ms");

            Console.WriteLine();

            Console.WriteLine("Selection sort : ");

            DateTime start2 = DateTime.Now;


            PrintArray(Selectionsort(original));


            DateTime end2 = DateTime.Now;

            TimeSpan timetaken2 = end2 - start2;

            Console.WriteLine();

            Console.WriteLine("Time taken for selection sort  : " + timetaken2.TotalMilliseconds + " ms");


            Console.WriteLine();

            Console.WriteLine("Merge sort : ");

            DateTime start3 = DateTime.Now;

            PrintArray(Mergesort(original));

            DateTime end3 = DateTime.Now;

            TimeSpan timetaken3 = end3 - start3;

            Console.WriteLine();

            Console.WriteLine("Time taken for merget sorting : " + timetaken3.TotalMilliseconds + " ms");

        }
        static void PrintArray(int[] n)
        {
            for ( int i = 0; i < n.Length; i++)
            {
                Console.Write(n[i] + " , ");
            }
        }


        static int[] rrandom(int size)
        {
            int[] random = new int[size];

            Random r = new Random();
            


            for (int i = 0; i < size ; i ++)
            {
                int r1 = r.Next(1, 101);
                random[i] = r1;
            }


            return random;
        }
        static int[] Selectionsort(int[] n)
        {
            


            for (int i = 0; i < n.Length - 1; i++)
            {
                int minimum = i;

                for (int j = i + 1 ; j < n.Length; j++)
                {
                    if (n[minimum] > n[j])
                    {
                        minimum = j;
                    }
                }

                int tmp = n[minimum];
                n[minimum] = n[i];
                n[i] = tmp;
            }

            return n;
        }

        static int[] Bubblesort(int[] original)
        {
            for ( int i = 0; i < original.Length - 1; i++)
            {
                for (int j = 0; j < original.Length - 1; j++)
                {
                    if (original[j] > original[j + 1])
                    {
                        int tmp = original[j];
                        original[j] = original[j + 1];
                        original[j + 1] = tmp;
                    }
                }

            }

            return original;
        }

        static int[] Mergesort(int[] array)
        {
            if (array.Length <= 1)
            {
                return array;
            }

            int mid = array.Length / 2;

            int[] left = new int[mid];
            int[] right = new int[array.Length - mid];

            for (int i = 0; i < mid; i++)
            {
                left[i] = array[i];
            }

            for (int i = mid; i < array.Length; i++)
            {
                right[i - mid] = array[i];
            }

            left = Mergesort(left);
            right = Mergesort(right);

            return Merge(left, right);
        }

        static int[] Merge(int[] left, int[] right)
        {
            int[] result = new int[left.Length + right.Length];

            int i = 0;
            int j = 0;
            int k = 0;

            while (i < left.Length && j < right.Length)
            {
                if (left[i] <= right[j])
                {
                    result[k++] = left[i++];
                }
                else
                {
                    result[k++] = right[j++];
                }
            }

            while (i < left.Length)
            {
                result[k++] = left[i++];
            }

            while (j < right.Length)
            {
                result[k++] = right[j++];
            }

            return result;
        }

    }
}
