// LeetCode 1. Two Sum (Easy)
// https://leetcode.com/problems/two-sum/
// Find the positions of two numbers that add up to target.

using System.Collections.Generic;

// Approach 1: Brute force - try every pair.
// Time: O(n^2), Space: O(1). LeetCode runtime ~30 ms.
public class SolutionBruteForce
{
    public int[] TwoSum(int[] nums, int target)
    {
        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                    return new int[] { i, j };
            }
        }
        return new int[] { };
    }
}

// Approach 2: Dictionary - remember numbers already seen.
// For each number, check if (target - number) was seen before.
// Time: O(n), Space: O(n). LeetCode runtime 4 ms (beats 95%).
public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        var seen = new Dictionary<int, int>(); // number -> its index
        for (int i = 0; i < nums.Length; i++)
        {
            int need = target - nums[i];
            if (seen.ContainsKey(need))
                return new int[] { seen[need], i };
            seen[nums[i]] = i;
        }
        return new int[] { };
    }
}
