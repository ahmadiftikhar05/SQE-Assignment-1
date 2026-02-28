using System;

namespace SearchLibrary
{
    public class JumpSearch
    {
        public static int Search(int[] arr, int target)
        {
            // Handle empty or null array
            if (arr == null || arr.Length == 0)
                return -1;

            int n = arr.Length;
            int step = (int)Math.Sqrt(n); // Jump size
            int prev = 0;

            // Jump through blocks
            while (prev < n && arr[Math.Min(step, n) - 1] < target)
            {
                prev = step;
                step += (int)Math.Sqrt(n);

                if (prev >= n)
                    return -1;
            }

            // Linear search within the block
            while (prev < Math.Min(step, n) && arr[prev] < target)
            {
                prev++;
            }

            // Check if element found
            if (prev < n && arr[prev] == target)
                return prev;

            return -1; // Element not found
        }
    }
}