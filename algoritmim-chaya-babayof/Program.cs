//Question 1
//We will solve this using a greedy approach:
//We iterate through the array element by element,
//checking at each step whether it is better to start a new sequence or continue the existing one.
//We will maintain a variable to store the maximum value achieved throughout the process.
//Time Complexity: 
//O(n) Because we iterate through the array only once.
//Space Complexity: 
//O(1) Because we only store a constant number of variables in memory.

using System.Drawing;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

static (int, int, int) MaxSubArray(int[] arr)
{
    int maxSum = arr[0];
    int currentSum = arr[0];
    int start = 0;
    int end = 0;
    int tmpStart = 0;

    for (int i = 1; i < arr.Length; i++)
    {
        int x = arr[i];

        if (x > x + currentSum)
        {
            currentSum = x;
            tmpStart = i;
        }
        else
        {
            currentSum = currentSum + x;
        }

        if (currentSum > maxSum)
        {
            maxSum = currentSum;
            start = tmpStart;
            end = i;
        }
    }

    return (maxSum, start, end);
}


//Question 2  - Implementation in the FastSetAllStore class
//Structure DescriptionWe will use a Hash Table where each entry stores its value (val) and the timestamp of its insertion (time).
//In addition, we will use three external variables:
//global_val: Stores the value used in the most recent setAll operation.
//time_set: Stores the timestamp of when the setAll operation was executed.
//timer: A counter that tracks the current time; it increments with every operation.
//The Logic:When retrieving a value, we compare its individual timestamp to time_set.
//If the value was inserted before the setAll operation, we return global_val.
//If it was inserted after (or if no setAll occurred), we return the val from the Hash Table.
//ComplexityTime Complexity:
//O(1) for all operations. Hash table operations(get / put) are O(1) on average, and setAll only involves updating a constant number of variables.
//Space Complexity: 
//O(n), proportional to the size of the Hash Table.

//Implementation in the FastSetAllStore class


//Question 3
//Logic
//We will solve this problem using Dynamic Programming (DP).
//We will iterate through the list and, for each element, determine the maximum possible value that can be achieved up to that point.
//Complexity
//Time Complexity:
//O(n ^ 2) We iterate through the list, and for each iteration, we perform another pass up to the current index.
//Space Complexity:
//O(n) We maintain a DP array (or a counting array) proportional to the size of the original list.

int Sequence(LinkedList<int> linkedList)
{
    int[] A = linkedList.ToArray();
    int n = A.Length;

    if (n == 0) return 0;

    int[] countArr = new int[n];
    for (int i = 0; i < n; i++)
    {
        countArr[i] = 1;
    }

    for (int i = 0; i < n; i++)
    {
        int x = A[i];
        for (int j = 0; j < i; j++)
        {
            int y = A[j];
            if (y <= x) 
            {
                countArr[i] = Math.Max(countArr[i], countArr[j] + 1);
            }
        }
    }

    int maxSequence = 0;
    for (int i = 0; i < n; i++)
    {
        if (countArr[i] > maxSequence)
        {
            maxSequence = countArr[i];
        }
    }

    return n - maxSequence;
}

//Question 4
//Logical Explanation
//We will iterate through the array while maintaining a Hash Table to store the cumulative sum (prefix sum)
//encountered so far and its frequency (e.g., {0: 1}, because the sum 0 is initially encountered once).
//For each element, we calculate the current_sum and check if current_sum - x exists in the table.
//If it does, it means we have found sub-arrays that satisfy the condition! We then add its frequency (count) to our total counter, count_all.
//Finally, we return count_all.
//ComplexityTime Complexity:
//O(n) – We traverse the array exactly once.
//Space Complexity:
//O(n) – In the worst case, we store a unique cumulative sum for every element in the array.

int CountSubarraySumX(int[] arr, int x)
{
    int countAll = 0;
    int currentSum = 0;

    Dictionary<int, int> T = new Dictionary<int, int>();

    T[0] = 1;

    for (int i = 0; i < arr.Length; i++)
    {
        int tmp = arr[i];
        currentSum += tmp;

        int target = currentSum - x;
        if (T.ContainsKey(target))
        {
            countAll += T[target];
        }

        if (T.ContainsKey(currentSum))
        {
            T[currentSum]++;
        }
        else
        {
            T[currentSum] = 1;
        }
    }

    return countAll;
}

//Question 5
//The solution is simply to take the maximum between T and S, plus 1.
//Run Time: O(1)
//Space Complexity: None

static int Min_taken(int N, int T, int S)
{
    return Math.Max(N - T, N - S) + 1;
}