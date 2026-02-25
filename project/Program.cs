//-----------------------------------------------------------Tamar Lindenfeld------------------------------------------------
using System;
using System.Collections.Generic; 
using System.Linq;

public class Exam
{
    static void func1(int[] arr, int n)
    {
        if (n == 0)
            return;

        int[] res = new int[n];
        res[0] = arr[0];
        int max = res[0];
        int imax = 0;
        int start = 0;
        int tempstart = 0;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > arr[i] + res[i - 1])
            {
                res[i] = arr[i];
                tempstart = i;
            }
            else
                res[i] = res[i - 1] + arr[i];

            if (res[i] > max)
            {
                max = res[i];
                imax = i;
                start = tempstart;
            }
        }

        for (int i = start; i <= imax; i++)
        {
            Console.Write(arr[i] + " ");
        }
    }

    class FastDS
    {
        struct Entry
        {
            public int val;
            public int time;
        }

        private Dictionary<int, Entry> _data = new Dictionary<int, Entry>();
        private int _globalVal = 0;
        private int _globalTime = -1;
        private int _currentTime = 0;
        public void Set(int key, int val)
        {
            _data[key] = new Entry { val = val, time = _currentTime++ };
        }
        public void SetAll(int val)
        {
            _globalVal = val;
            _globalTime = _currentTime++;
        }
        public int Get(int key)
        {
            if (!_data.ContainsKey(key) || _data[key].time < _globalTime)
                return _globalVal;
            return _data[key].val;
        }
    }

    static int func3(LinkedList<int> ls)
    {
        if (ls == null || ls.Count == 0)
            return 0;

        int[] nums = ls.ToArray();
        int n = nums.Length;

        List<int> tails = new List<int>();

        for (int i=0; i<nums.Length;i++)
        {
            int pos = UpperBound(tails, nums[i]);

            if (pos == tails.Count)
            {
                tails.Add(nums[i]);
            }
            else
            {
                tails[pos] = nums[i];
            }
        }

        int maxLen = tails.Count;
        return n - maxLen;
    }

    static int UpperBound(List<int> list, int target)
    {
        int low = 0, high = list.Count;
        while (low < high)
        {
            int mid = low + (high - low) / 2;
            if (list[mid] <= target) 
                low = mid + 1;
            else
                high = mid;
        }
        return low;
    }
    static int func4(int x, int[] arr)
    {
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            int sum = 0;
            for (int j = i; j < arr.Length; j++)
            {
                sum += arr[j];
                if (sum == x)
                    count++;
            }
        }
        return count;
    }
    ////max(N-T+1,N-S+1)
    static int func5(int N, int S, int T)
    {
        return Math.Max(N - S + 1, N - T + 1);
    }
}

