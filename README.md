# C# Collection Patterns — LeetCode Revision Guide

> First identify what information the problem requires: existence, frequency, index, order, or majority. Then choose the simplest data structure that preserves it.

## Quick reference

| Pattern | Recognition cue | Tool | Time | Space | Practice |
|---|---|---|---|---|---|
| [1. Membership tracking](#1-membership-tracking) | Have I seen this before? | `HashSet<T>` | O(n) avg. | O(k) | LC 217 |
| [2. Membership consumption](#2-membership-consumption) | Match each unique item once | `HashSet.Remove()` | O(n + m) avg. | O(k) | LC 349 |
| [3. Frequency counting](#3-frequency-counting) | How many occurrences? | `Dictionary<T, int>` | O(n) avg. | O(k) | LC 242, 169 |
| [4. Frequency array](#4-frequency-array) | Small, fixed key range | `int[]` | O(n + R) | O(R) | LC 242 |
| [5. Frequency consumption](#5-frequency-consumption) | Is supply sufficient for demand? | Array / Dictionary | O(n + m) | O(R) / O(k) | LC 383 |
| [6. Two-pass frequency lookup](#6-two-pass-frequency-lookup) | Frequency + original order | Array / Dictionary | O(n + R)* | O(R) / O(k) | LC 387 |
| [7. Complement lookup](#7-complement-lookup) | Find the missing partner | `Dictionary<TKey, TValue>` | O(n) avg. | O(n) | LC 1 |
| [8. Running maximum and threshold](#8-running-maximum-and-threshold) | Highest count / required count | Dictionary + counter | O(n) avg. | O(k) | LC 169 |
| [9. Boyer-Moore majority vote](#9-boyer-moore-majority-vote) | Occurs more than half the time | Two variables | O(n) | O(1) | LC 169 |
| [10. Two pointers](#10-two-pointers) | Compare, compact, or merge in place | Read/write indexes | O(n + m) / O(n) | O(1) working* | LC 350, 125, 283, 88, 167 |
| [11. Set difference](#11-set-difference) | Unique elements exclusive to one input | `Except()` / `ExceptWith()` | O(n + m) avg. | O(n + m) | LC 2215 |
| [12. One-to-one mapping](#12-one-to-one-mapping) | Consistent and unique target assignment | Dictionary + HashSet | O(n) avg. | O(k) | LC 205, 290 |
| [13. Sliding Window](#13-sliding-window) | Contiguous subarray or substring, fixed length or validity condition | Two pointers + running state | O(n) avg. | O(1) for sum / O(k) for distinct keys | LC 643, 1456, 3, 209 |
| [14. Prefix Sum](#14-prefix-sum) | Cumulative totals or contiguous range sums | Running total / prefix array / dictionary (frequency or earliest index) | O(n) avg. build or scan; O(1) range query | O(1) running total / O(n) stored prefixes | LC 1480, 724, 303, 560, 525 |
| [15. Dictionary-based grouping](#15-dictionary-based-grouping) | Collect items by a shared key | `Dictionary<TKey, List<TValue>>` | O(n) avg.* | O(n) | LC 49, 1282 |

`n`, `m` = input lengths; `k` = distinct keys stored; `R` = size of the possible key range. Space is auxiliary space (excluding returned output). Hash-based times are average-case, with amortized insertions. *For two-pass lookup, the dictionary version takes O(n) average time; array initialization adds O(R). For a fixed range such as 26 letters, O(R) becomes O(1).

*For two pointers, working space excludes result construction and storage; sorting unsorted inputs adds time and stack space.

## Choose the collection

| Need | Choose |
|---|---|
| Existence or unique items | `HashSet<T>` |
| Frequency of arbitrary keys | `Dictionary<T, int>` |
| Frequency of small, contiguous keys | `int[]` |
| Associated index or object | `Dictionary<TKey, TValue>` |
| Original order or index | Scan the original array/string/list |
| Guaranteed strict majority only | Boyer-Moore |
| Compare sorted collections | Two pointers |
| Compare symmetric positions without copying | Opposite-direction pointers |
| Compact accepted elements in place | Same-direction read/write pointers |
| Merge sorted inputs into space at the end | Backward merge |
| Target sum in a sorted array | Conditional inward pointers |
| Unique elements absent from another collection | Set difference |
| Consistent one-to-one relationships | Dictionary + HashSet or two dictionaries |
| Fixed-length contiguous range | Fixed-size sliding window |
| Longest or shortest contiguous range satisfying a condition | Variable-size sliding window |
| Cumulative totals or contiguous range sums | Prefix sum |
| Equal sums on either side of an index | Total sum + running left sum |
| Repeated immutable range-sum queries | Prefix array with leading zero |
| Longest subarray with target sum or equal counts | Prefix sum + earliest-index dictionary |
| Collect actual items under shared keys | Dictionary of lists / ToLookup |

## 1. Membership tracking

**When:** Detect duplicates or check whether an element has already been seen.

**Template — [LC 217: Contains Duplicate](https://leetcode.com/problems/contains-duplicate/)**

```csharp
public bool ContainsDuplicate(int[] nums)
{
    var seen = new HashSet<int>();
    foreach (int num in nums)
    {
        if (!seen.Add(num))
            return true;
    }
    return false;
}
```

**Remember:** `Add()` returns false for an existing element. No separate `Contains()` call is needed.

| HashSet operation | Meaning | Mutates? |
|---|---|---|
| `Add(item)` | True if newly added | Yes |
| `Contains(item)` | True if present | No |
| `Remove(item)` | True if successfully removed | Yes |
| `Count` | Number of unique elements | No |
| `SetEquals(other)` | Same distinct elements | No |
| `IntersectWith(other)` | Retain common elements | Yes |
| `ExceptWith(other)` | Remove common elements | Yes |

**Pitfall:** A set discards duplicate counts and does not guarantee enumeration order. It cannot determine whether two strings are anagrams.

## 2. Membership consumption

**When:** Match an element at most once, even if the inputs contain duplicates.

**Template — [LC 349: Intersection of Two Arrays](https://leetcode.com/problems/intersection-of-two-arrays/)**

```csharp
public int[] Intersection(int[] nums1, int[] nums2)
{
    var lookup = new HashSet<int>(nums1);
    var result = new List<int>();

    foreach (int num in nums2)
    {
        if (lookup.Remove(num))
            result.Add(num);
    }
    return result.ToArray();
}
```

**Remember:** `Remove()` checks membership and consumes it in one operation. A second occurrence cannot match again. Build the set from the smaller input when useful.

**Pitfall:** Do not use `!lookup.Add(num)` to test membership in the first input; it inserts previously absent values, creating false matches.

Built-in alternatives: `lookup.IntersectWith(nums2)` (mutates the set), or `nums1.Intersect(nums2).ToArray()` (LINQ, distinct result).

## 3. Frequency counting

**When:** Count occurrences of arbitrary or sparse keys; find duplicates, most frequent items, or compare frequencies.

**Template — Dictionary (non-LINQ)**

```csharp
var counts = new Dictionary<int, int>();
foreach (int num in nums)
{
    counts.TryGetValue(num, out int count);
    counts[num] = count + 1;
}
```

Example: `[1, 2, 1, 3, 2, 1]` → `1:3, 2:2, 3:1`.

**LINQ alternative**

```csharp
var counts = nums.GroupBy(n => n)
                 .ToDictionary(g => g.Key, g => g.Count());
```

**Remember:** For `int` values, a missing key makes `TryGetValue()` set the output to zero. The indexer inserts or updates a value. When enumerating a dictionary, use `item.Key` and `item.Value` directly.

**Pitfall:** `ToDictionary()` throws on duplicate keys; group first when counting. LINQ grouping allocates O(n) intermediate storage, whereas manual counting uses O(k) space.

## 4. Frequency array

**When:** Keys can map to a small, known, contiguous range; avoid hashing.

```csharp
int[] counts = new int[26];
foreach (char c in s)
    counts[c - 'a']++;
```

C# character subtraction produces an integer index: `'a' - 'a' = 0`, `'b' - 'a' = 1`, `'z' - 'a' = 25`.

| Range | Array | Index |
|---|---|---|
| Lowercase a–z | `int[26]` | `c - 'a'` |
| Digit characters 0–9 | `int[10]` | `c - '0'` |
| ASCII characters | `int[128]` | `c` |
| Integers 0–100 | `int[101]` | `num` |

**Template — [LC 242: Valid Anagram](https://leetcode.com/problems/valid-anagram/)**

```csharp
public bool IsAnagram(string s, string t)
{
    if (s.Length != t.Length)
        return false;

    int[] counts = new int[26];
    for (int i = 0; i < s.Length; i++)
    {
        counts[s[i] - 'a']++;
        counts[t[i] - 'a']--;
    }

    foreach (int count in counts)
    {
        if (count != 0)
            return false;
    }
    return true;
}
```

**Remember:** All final counts must be zero. With 26 letters, time is O(n) and space O(1).

**Pitfall:** Negative counts during the combined loop may be balanced later. Do not return early just because a temporary count is negative. Validate the key range before indexing.

## 5. Frequency consumption

**When:** Available items have limited quantities; satisfy demand without reusing an occurrence.

**Template — [LC 383: Ransom Note](https://leetcode.com/problems/ransom-note/)**

```csharp
public bool CanConstruct(string ransomNote, string magazine)
{
    if (ransomNote.Length > magazine.Length)
        return false;

    int[] counts = new int[26];
    foreach (char c in magazine)
        counts[c - 'a']++;

    foreach (char c in ransomNote)
    {
        if (--counts[c - 'a'] < 0)
            return false;
    }
    return true;
}
```

**Dictionary equivalent** (inside the demand loop; counts already built):

```csharp
if (!counts.TryGetValue(item, out int count) || count == 0)
    return false;
counts[item] = count - 1;
```

**Remember:** Build supply first, then consume demand. Positive leftovers are allowed. Negative counts mean insufficient supply, so return immediately.

**Pitfall:** `--count` checks the updated value; `count--` checks the old value. Early negative-count validation is safe here because no later operation restores supply.

## 6. Two-pass frequency lookup

**When:** Find the first item satisfying a frequency condition while preserving original order.

**Template — [LC 387: First Unique Character in a String](https://leetcode.com/problems/first-unique-character-in-a-string/)**

```csharp
public int FirstUniqChar(string s)
{
    int[] counts = new int[26];
    foreach (char c in s)
        counts[c - 'a']++;

    for (int i = 0; i < s.Length; i++)
    {
        if (counts[s[i] - 'a'] == 1)
            return i;
    }
    return -1;
}
```

**Remember:** Pass 1 builds frequencies; pass 2 scans the original input. `== 1` means unique; `> 1` means repeated. Two consecutive O(n) loops are O(n), not O(n²).

**Pitfall:** Do not scan the frequency array to find the first original occurrence; its indexes represent characters, not input positions. With a dictionary built from the same input, `counts[s[i]]` is safe because the key is guaranteed to exist.

## 7. Complement lookup

**When:** Find a pair satisfying a target sum without a nested search.

**Core idea:** `complement = target - current`.

**Template — [LC 1: Two Sum](https://leetcode.com/problems/two-sum/)**

```csharp
public int[] TwoSum(int[] nums, int target)
{
    var lookup = new Dictionary<int, int>();
    for (int i = 0; i < nums.Length; i++)
    {
        int complement = target - nums[i];
        if (lookup.TryGetValue(complement, out int index))
            return new int[] { index, i };

        lookup[nums[i]] = i;
    }
    return Array.Empty<int>();
}
```

**Remember:** Key = number, value = original index. Use a HashSet instead if only pair existence or actual numbers are needed.

**Pitfall:** Search before inserting to avoid matching the current element with itself. This also handles `[3, 3]`, target `6`. Do not build a dictionary directly from duplicate keys with `ToDictionary()`.

## 8. Running maximum and threshold

**When:** Find the most frequent item or return when a required frequency is reached.

**Running maximum** (inside the frequency-counting loop):

```csharp
counts.TryGetValue(num, out int count);
counts[num] = ++count;
if (count > maxCount)
{
    maxCount = count;
    maxKey = num;
}
```

Initialize `maxCount` and `maxKey` before the loop; handle empty input if allowed.

**Threshold — [LC 169: Majority Element](https://leetcode.com/problems/majority-element/)**

```csharp
public int MajorityElement(int[] nums)
{
    var counts = new Dictionary<int, int>();
    int threshold = nums.Length / 2;
    foreach (int num in nums)
    {
        counts.TryGetValue(num, out int count);
        counts[num] = ++count;
        if (count > threshold)
            return num;
    }
    throw new InvalidOperationException("No majority element.");
}
```

**Remember:** Update the maximum while counting instead of scanning the dictionary again. A known threshold permits early termination.

**Pitfall:** The most frequent element is not necessarily a majority. Majority means strictly more than half, not half or more.

## 9. Boyer-Moore majority vote

**When:** Find a strict majority in O(n) time and O(1) space; no frequency table needed.

**Template — LC 169 (majority guaranteed)**

```csharp
public int MajorityElement(int[] nums)
{
    int candidate = 0;
    int count = 0;
    foreach (int num in nums)
    {
        if (count == 0)
            candidate = num;

        if (num == candidate)
            count++;
        else
            count--;
    }
    return candidate;
}
```

**Dry run:** `[2, 2, 1, 1, 1, 2, 2]`

| Number | Candidate | Vote balance |
|---|---|---|
| 2 | 2 | 1 |
| 2 | 2 | 2 |
| 1 | 2 | 1 |
| 1 | 2 | 0 |
| 1 | 1 | 1 |
| 2 | 1 | 0 |
| 2 | 2 | 1 |

**Why it works:** Each pair of different elements cancels. The strict majority has more occurrences than all other elements combined, so it cannot be eliminated.

**Pitfall:** `count` is the remaining vote balance, not the actual frequency. If a majority is not guaranteed, verify the candidate with a second pass (also handle empty input):

```csharp
int frequency = 0;
foreach (int num in nums)
    if (num == candidate)
        frequency++;
bool isMajority = frequency > nums.Length / 2;
```

| Approach | Time | Auxiliary space |
|---|---|---|
| Frequency dictionary | O(n) avg. | O(k) |
| Sorting (mutates input) | O(n log n) | O(log n) stack |
| Boyer-Moore | O(n) | O(1) |

## 10. Two pointers

### 10.1 Parallel traversal

**When:** Compare or intersect two sorted collections without nested searches.

**Template — [LC 350: Intersection of Two Arrays II](https://leetcode.com/problems/intersection-of-two-arrays-ii/)**

```csharp
// Assumes both arrays are already sorted.
int i = 0, j = 0;
var result = new List<int>();

while (i < nums1.Length && j < nums2.Length)
{
    if (nums1[i] == nums2[j])
    {
        result.Add(nums1[i]);
        i++;
        j++;
    }
    else if (nums1[i] < nums2[j])
        i++;
    else
        j++;
}

return result.ToArray();
```

**Remember:** On a match, advance both pointers. Otherwise, advance the pointer to the smaller element. Sorted order makes it safe to discard that element. Matching duplicates are preserved.

**Complexity:** O(n + m) time for sorted inputs; O(1) working space excluding result construction and storage. The result list uses O(min(n, m)) space in the worst case. Sorting unsorted arrays adds O(n log n + m log m) time and sorting-stack space.

**Pitfalls:** Check both pointer boundaries before indexing. `Array.Sort()` mutates the input. LINQ `Intersect()` returns distinct values and does not preserve matching duplicates.

### 10.2 Opposite-direction pointers (inward traversal)

**When:** Compare symmetric positions, validate a palindrome or process an array from both ends without extra storage.

**Template — [LC 125: Valid Palindrome](https://leetcode.com/problems/valid-palindrome/)**

```csharp
public bool IsPalindrome(string s)
{
    int left = 0, right = s.Length - 1;

    while (left < right)
    {
        if (!char.IsLetterOrDigit(s[left]))
        {
            left++;
            continue;
        }

        if (!char.IsLetterOrDigit(s[right]))
        {
            right--;
            continue;
        }

        if (char.ToLowerInvariant(s[left]) !=
            char.ToLowerInvariant(s[right]))
            return false;

        left++;
        right--;
    }

    return true;
}
```

**Remember:** Start at opposite ends, skip irrelevant elements independently, compare valid elements, and move both pointers inward. Stop when they meet or cross.

**Complexity:** O(n) time and O(1) auxiliary space. Creating a cleaned copy first is also correct but requires O(n) auxiliary space.

**Pitfalls:** Recheck the loop boundary after skipping an element. Do not move both pointers when only one element needs skipping. A string with no alphanumeric characters is a valid palindrome under LC 125's rules.

### 10.3 Same-direction pointers (read/write)

**When:** Move or compact selected elements in place while preserving their relative order, such as moving zeroes or removing duplicates.

**Template — [LC 283: Move Zeroes](https://leetcode.com/problems/move-zeroes/)**

```csharp
public void MoveZeroes(int[] nums)
{
    int write = 0;

    for (int read = 0; read < nums.Length; read++)
    {
        if (nums[read] != 0)
        {
            if (write != read)
                (nums[write], nums[read]) = (nums[read], nums[write]);

            write++;
        }
    }
}
```

**Remember:** Read scans every element; write marks the next position for an accepted element. Advance write only after accepting an element. The prefix before write contains the processed non-zero elements in original order; the processed region from write to read (exclusive, before processing read) contains zeroes.

**Complexity:** O(n) time and O(1) auxiliary space. Skip self-swaps when read equals write.

**Alternative:** Copy each non-zero value to the next write position, then fill the remaining positions with zeroes; also O(n) time and O(1) auxiliary space.

**Pitfalls:** Every loop iteration must advance a pointer or exit. Start both pointers at zero so the first element is processed. Do not advance write when skipping zeroes. Preserve the original non-zero ordering.

### 10.4 Backward merge (parallel read pointers + write pointer)

**When:** Merge sorted inputs in place when the destination has unused capacity at the end. Filling from right to left protects unread elements.

**Template — [LC 88: Merge Sorted Array](https://leetcode.com/problems/merge-sorted-array/)**

```csharp
public void Merge(int[] nums1, int m, int[] nums2, int n)
{
    int p1 = m - 1;
    int p2 = n - 1;
    int write = m + n - 1;

    while (p2 >= 0)
    {
        if (p1 >= 0 && nums1[p1] > nums2[p2])
            nums1[write--] = nums1[p1--];
        else
            nums1[write--] = nums2[p2--];
    }
}
```

**Remember:** p1 and p2 track the largest remaining elements; write tracks the next destination. Copy the larger value; decrement its read pointer and write. The suffix after write is already merged. When p2 is exhausted, any remaining nums1 elements are already in place.

**Complexity:** O(m + n) time, O(1) auxiliary space.

**Pitfalls:** Initialize read pointers to valid count minus one (including -1 for empty inputs). Guard p1 before indexing. Do not stop just because p1 has reached -1. Copy values rather than swapping; the destination contains no data that needs preserving. Equal values can be taken from either side.

### 10.5 Sorted pair search (conditional inward movement)

**When:** Find a pair meeting a target sum in a sorted array without a hash table.

**Template — [LC 167: Two Sum II](https://leetcode.com/problems/two-sum-ii-input-array-is-sorted/)**

```csharp
public int[] TwoSum(int[] numbers, int target)
{
    int left = 0, right = numbers.Length - 1;
    while (left < right)
    {
        int sum = numbers[left] + numbers[right];
        if (sum > target)
            right--;
        else if (sum < target)
            left++;
        else
            return new[] { left + 1, right + 1 };
    }
    return Array.Empty<int>();
}
```

**Remember:** If the sum is too small, even the largest remaining partner cannot match the left value, so discard left. If too large, even the smallest remaining partner cannot match the right value, so discard right.

**Complexity:** O(n) time and O(1) auxiliary space.

**Pitfalls:** Requires sorted input. Stop at left == right to avoid reusing an element. LC 167 asks for 1-based indices. Use a wider sum type if integer overflow is possible outside LC 167's constraints. For unsorted Two Sum, prefer the complement lookup pattern (#7).

## 11. Set difference

**When:** Find distinct elements in one collection that are absent from another.

**Template — [LC 2215: Find the Difference of Two Arrays](https://leetcode.com/problems/find-the-difference-of-two-arrays/)**

```csharp
public IList<IList<int>> FindDifference(int[] nums1, int[] nums2)
{
    var set1 = new HashSet<int>(nums1);
    var set2 = new HashSet<int>(nums2);

    set1.ExceptWith(nums2);
    set2.ExceptWith(nums1);

    return new List<IList<int>>
    {
        new List<int>(set1),
        new List<int>(set2)
    };
}
```

**LINQ alternative:** `nums1.Except(nums2).ToList()` and `nums2.Except(nums1).ToList()`.

**Remember:** Difference is directional: A − B is not generally B − A. Both methods produce unique elements. `ExceptWith()` mutates the set; LINQ `Except()` does not and is deferred until enumeration.

**Complexity:** O(n + m) average time and O(n + m) auxiliary space for both directions.

**Pitfall:** Do not compute the second difference against a set already modified by the first difference. Use the original inputs.

| Operation | HashSet method (mutating) | LINQ equivalent |
|---|---|---|
| Common elements | `IntersectWith()` | `Intersect()` |
| All unique elements | `UnionWith()` | `Union()` |
| Only in first collection | `ExceptWith()` | `Except()` |
| Exclusive to either collection | `SymmetricExceptWith()` | No direct equivalent |

## 12. One-to-one mapping

**When:** Match two sequences while ensuring each source maps consistently to exactly one target and no two sources share a target.

**Template — [LC 205: Isomorphic Strings](https://leetcode.com/problems/isomorphic-strings/)**

```csharp
public bool IsIsomorphic(string s, string t)
{
    if (s.Length != t.Length)
        return false;

    var mapping = new Dictionary<char, char>();
    var used = new HashSet<char>();

    for (int i = 0; i < s.Length; i++)
    {
        if (mapping.TryGetValue(s[i], out var target))
        {
            if (target != t[i])
                return false;
        }
        else
        {
            if (!used.Add(t[i]))
                return false;

            mapping[s[i]] = t[i];
        }
    }
    return true;
}
```

**Remember:** Dictionary enforces consistent source mappings; HashSet enforces unique targets. Two dictionaries (forward and reverse) also work.

**Complexity:** O(n) average time, O(k) auxiliary space for k distinct source characters (O(1) for a fixed alphabet).

**Pitfalls:** A dictionary does not guarantee unique values. Check target uniqueness only when creating a new mapping. `"ab"` / `"cc"` and `"aa"` / `"ab"` must fail; `"egg"` / `"add"` must pass.

**Related practice:** [LC 290: Word Pattern](https://leetcode.com/problems/word-pattern/).

## 13. Sliding Window

**When:** A problem asks about contiguous subarrays or substrings, and the window state can be updated efficiently as elements enter or leave.

### 13.1 Fixed-size window

**Recognition:** Exactly k consecutive elements; maximum/minimum sum or average of length k; count matching elements in a substring of length k.

**Template — [LC 643: Maximum Average Subarray I](https://leetcode.com/problems/maximum-average-subarray-i/)**

```csharp
public double FindMaxAverage(int[] nums, int k)
{
    int left = 0;
    int currentSum = 0;
    int maxSum = int.MinValue;

    for (int right = 0; right < nums.Length; right++)
    {
        currentSum += nums[right];

        if (right - left + 1 == k)
        {
            maxSum = Math.Max(maxSum, currentSum);

            currentSum -= nums[left];
            left++;
        }
    }

    return (double)maxSum / k;
}
```

**Remember:** Add incoming element → if window size is k, process it → remove outgoing element → advance left. Maintain the window every time, even when the result does not improve.

**Invariant:** When evaluating a window, currentSum equals the sum of exactly k consecutive elements from left through right (inclusive).

**Complexity:** O(n) time, O(1) auxiliary space for a running sum. Other window state may require a set, dictionary, or frequency array.

**Pitfalls:** Initialize a running maximum to int.MinValue (or the first complete window's sum), not zero, when negative values are possible. Do not remove an outgoing element only when a new maximum is found. For a fixed k, compare sums and divide once using floating-point division; do not round the answer. Assume 1 <= k <= nums.Length; use a wider sum type if the constraints permit overflow.

**Related practice:** LC 1456 (vowel count), LC 567 and LC 438 (frequency comparisons).

### 13.2 Variable-size window — longest valid window

**Recognition:** Longest contiguous substring/subarray satisfying a constraint that can be restored by shrinking from the left.

**Template — [LC 3: Longest Substring Without Repeating Characters](https://leetcode.com/problems/longest-substring-without-repeating-characters/)**

```csharp
public int LengthOfLongestSubstring(string s)
{
    int left = 0, maxLength = 0;
    var seen = new HashSet<char>();

    for (int right = 0; right < s.Length; right++)
    {
        while (seen.Contains(s[right]))
        {
            seen.Remove(s[left]);
            left++;
        }

        seen.Add(s[right]);
        maxLength = Math.Max(maxLength, right - left + 1);
    }

    return maxLength;
}
```

**Remember:** Expand, shrink until valid, then update the maximum. Here, shrink before adding the incoming duplicate so the set correctly represents unique window characters.

**Invariant:** After adding the incoming character, the set contains exactly the distinct characters in the valid window [left, right]. Window length = right - left + 1.

**Complexity:** O(n) average time: both pointers only advance, so each character is added and removed at most once. O(min(n, alphabet size)) auxiliary space.

**Alternative — last-seen index jump:** Maintain a Dictionary<char, int> of last-seen indices. On a match, set left = Math.Max(left, previousIndex + 1); then update the stored index and maximum length. This avoids repeated individual removals. Never move left backwards (test "abba"). Same asymptotic complexity.

**Pitfalls:** Use while, not if: several elements may need to leave before validity is restored. Do not update the maximum while invalid. Return zero for an empty string. A HashSet alone does not represent multiplicities; use frequencies when the constraint allows repeated elements.

### 13.3 Variable-size window — shortest valid window

**Recognition:** Minimum-length contiguous subarray or substring satisfying a condition, where extending the window can establish validity and shrinking can lose it.

**Template — [LC 209: Minimum Size Subarray Sum](https://leetcode.com/problems/minimum-size-subarray-sum/)**

```csharp
public int MinSubArrayLen(int target, int[] nums)
{
    int left = 0, sum = 0;
    int minLength = int.MaxValue;

    for (int right = 0; right < nums.Length; right++)
    {
        sum += nums[right];

        while (sum >= target)
        {
            minLength = Math.Min(minLength, right - left + 1);
            sum -= nums[left];
            left++;
        }
    }

    return minLength == int.MaxValue ? 0 : minLength;
}
```

**Remember:** Expand → while valid, record minimum length → remove outgoing element → advance left. Record the candidate before shrinking.

**Why it works:** With positive elements, extending cannot decrease the sum and shrinking cannot increase it. Each feasible window ending at right is shortened until invalid. Negative numbers break this monotonicity; do not apply the same sum-based approach blindly.

**Complexity:** O(n) time, O(1) auxiliary space; each pointer advances at most n times.

**Pitfalls:** The requirement is sum >= target, not equality. Initialize minLength to int.MaxValue, update with Math.Min, and return 0 if no valid window exists. Test target 7 with [8] (1), [2,3,1,2,4,3] (2), and [1,2] (0).

| Goal | Shrink condition | Update result |
|---|---|---|
| Longest valid window | While invalid | After shrinking |
| Shortest valid window | While valid | Before each shrink |

## 14. Prefix Sum

**When:** Compute cumulative totals, efficiently answer range sums, or find subarrays with a target sum. Running totals work with positive, zero, and negative numbers.

### 14.1 Running prefix sum

**Recognition:** Running totals or cumulative sums through each index.

**Template — [LC 1480: Running Sum of 1d Array](https://leetcode.com/problems/running-sum-of-1d-array/)**

```csharp
public int[] RunningSum(int[] nums)
{
    int[] result = new int[nums.Length];
    int sum = 0;

    for (int i = 0; i < nums.Length; i++)
    {
        sum += nums[i];
        result[i] = sum;
    }

    return result;
}
```

**Remember:** result[i] = sum of nums[0..i] inclusive. Equivalently, prefix[0] = nums[0] (for nonempty input), and prefix[i] = prefix[i - 1] + nums[i] for i >= 1.

**In-place alternative:** Start at i = 1 and use nums[i] += nums[i - 1]. Return nums. Only use when input mutation is allowed.

**Complexity:** O(n) time, O(1) auxiliary space excluding the returned array; O(n) additional array storage if preserving the input. In-place uses no additional array.

**Pitfalls:** Do not access index -1. Initialize the running total to zero. Use long when cumulative totals can exceed the int range. Distinguish inclusive prefix arrays of length n from the leading-zero variant of length n + 1 used for range queries.

### 14.2 Prefix sum — left vs. right sum

**Recognition:** Pivot/equilibrium index, compare sums on either side of an element without repeatedly summing ranges.

**Template — [LC 724: Find Pivot Index](https://leetcode.com/problems/find-pivot-index/)**

```csharp
public int PivotIndex(int[] nums)
{
    int totalSum = 0;
    foreach (int num in nums)
        totalSum += num;

    int leftSum = 0;

    for (int i = 0; i < nums.Length; i++)
    {
        int rightSum = totalSum - leftSum - nums[i];

        if (leftSum == rightSum)
            return i;

        leftSum += nums[i];
    }

    return -1;
}
```

**Remember:** rightSum = totalSum - leftSum - nums[i]. Check equality before adding the current element to leftSum. No prefix array is necessary.

**Invariant:** At the start of iteration i, leftSum is the sum strictly before i; rightSum excludes the pivot and includes everything after it. Scan left to right to return the first matching index.

**Complexity:** O(n) time (two linear passes), O(1) auxiliary space. Works with negative numbers.

**Pitfalls:** Do not include the current element on either side. Empty sides have sum zero. Return -1 when no pivot exists. Use long if cumulative sums may overflow.

### 14.3 Prefix sum — precomputed range queries

**Recognition:** Many sum queries over different contiguous ranges of an immutable array.

**Template — [LC 303: Range Sum Query - Immutable](https://leetcode.com/problems/range-sum-query-immutable/)**

```csharp
public class NumArray
{
    private readonly int[] _prefixSum;

    public NumArray(int[] nums)
    {
        _prefixSum = new int[nums.Length + 1];

        for (int i = 0; i < nums.Length; i++)
            _prefixSum[i + 1] = _prefixSum[i] + nums[i];
    }

    public int SumRange(int left, int right)
    {
        return _prefixSum[right + 1] - _prefixSum[left];
    }
}
```

**Remember:** prefix[i] = sum of the first i input elements. For inclusive [left, right], subtract prefix[left] from prefix[right + 1]. The leading zero handles left = 0 without a special case.

**Example:** nums = [2,4,1,5,3]; prefix = [0,2,6,7,12,15]. SumRange(1,3) = prefix[4] - prefix[1] = 12 - 2 = 10.

**Complexity:** O(n) preprocessing and storage, O(1) per query, O(n + Q) total for Q queries. Negative values are supported.

**Pitfalls:** Do not confuse the array index with the number of elements in a prefix. The right endpoint is inclusive, so use right + 1. Prefix values become stale if the source changes; this approach assumes a fixed snapshot. Use long when required by numeric constraints. readonly prevents field reassignment, not mutation of its array contents; keep the array private.

### 14.4 Prefix sum — count subarrays with target sum

**Recognition:** Count contiguous nonempty subarrays whose sum equals k, including inputs with negative numbers or zeros. A sliding window is not generally valid because adding or removing a negative number changes the sum unpredictably.

**Template — [LC 560: Subarray Sum Equals K](https://leetcode.com/problems/subarray-sum-equals-k/)**

```csharp
public int SubarraySum(int[] nums, int k)
{
    var lookup = new Dictionary<int, int>();
    lookup[0] = 1;

    int prefixSum = 0;
    int result = 0;

    foreach (int num in nums)
    {
        prefixSum += num;

        if (lookup.TryGetValue(prefixSum - k, out int frequency))
            result += frequency;

        lookup.TryGetValue(prefixSum, out int count);
        lookup[prefixSum] = count + 1;
    }

    return result;
}
```

**Remember:** currentPrefix - previousPrefix = k; therefore look up currentPrefix - k. Dictionary keys are earlier prefix sums; values are their frequencies. Each matching earlier prefix represents a distinct subarray ending at the current element.

- Seed 0 with frequency 1 for the empty prefix, so subarrays starting at index 0 are counted.
- Add the matching frequency, not merely one.
- Look up the complement before recording the current prefix; otherwise k = 0 can count an empty subarray.
- No prefix array is required. Use a running sum.
- Example: nums = [1,-1,1], k = 1. Prefix sums encountered are 1,0,1; matching frequencies are 1,0,2, giving result 3.

**Complexity:** O(n) average time, O(n) worst-case auxiliary space (distinct prefixes). Use long when sums or the count can exceed int.

### 14.5 Prefix sum — longest balanced subarray (earliest index)

**Recognition:** Find the longest contiguous subarray with a specified sum or equal counts of two categories.

**Template — [LC 525: Contiguous Array](https://leetcode.com/problems/contiguous-array/)**

Treat 0 as -1 and 1 as +1 without constructing another array. Equal counts of zeros and ones then correspond to a subarray sum of zero. The same prefix sum at two boundaries means that their intervening subarray has sum zero.

```csharp
public int FindMaxLength(int[] nums)
{
    var firstSeen = new Dictionary<int, int>();
    firstSeen[0] = -1;
    int prefixSum = 0;
    int maxLength = 0;

    for (int i = 0; i < nums.Length; i++)
    {
        prefixSum += nums[i] == 0 ? -1 : 1;

        if (firstSeen.TryGetValue(prefixSum, out int index))
            maxLength = Math.Max(maxLength, i - index);
        else
            firstSeen[prefixSum] = i;
    }

    return maxLength;
}
```

**Remember:** Seed 0 at index -1 to handle subarrays starting at index 0. Preserve the earliest index for each prefix sum, since it produces the longest possible subarray ending at the current index. For a general target k, look up prefixSum - k before recording the current prefix if absent.

**Example:** nums = [0,1,0,1,1,1,0]. Transformed prefixes are -1,0,-1,0,1,2,1. The longest length is 4, even though the last match has length 2. Use Math.Max rather than overwriting the result.

| Objective | Dictionary value | Seed | Update |
|---|---|---|---|
| Count subarrays (LC 560) | Frequency | [0] = 1 | Add matching frequency |
| Longest balanced subarray (LC 525) | Earliest index | [0] = -1 | Max of current length and best length |

**Complexity:** O(n) average time, O(n) auxiliary space. No transformed array is required.

## 15. Dictionary-based grouping

**Recognition:** Group actual items by a shared characteristic (category, ID, computed signature). Unlike frequency counting, retain group members, not just counts.

### 15.1 Build groups with a dictionary of lists

**Template:** Group employee names by department, using an existing employee collection.

```csharp
var groups = new Dictionary<string, List<string>>();

foreach (var employee in employees)
{
    string key = employee.Department;

    if (!groups.TryGetValue(key, out var members))
    {
        members = new List<string>();
        groups[key] = members;
    }

    members.Add(employee.Name);
}
```

**Remember:** Compute the key; look up its group; create a list only if absent; add the item unconditionally. Updating the list through members updates the same list referenced by the dictionary. Choose a key that represents the desired grouping equivalence.

**LINQ equivalents:**

```csharp
var groups = employees.GroupBy(e => e.Department)
    .ToDictionary(g => g.Key, g => g.Select(e => e.Name).ToList());

var lookup = employees.ToLookup(e => e.Department, e => e.Name);
```

GroupBy + ToDictionary produces a mutable dictionary of lists. ToLookup produces a grouping snapshot without collection mutation methods; querying a missing key returns an empty sequence instead of throwing. Neither makes the underlying elements immutable.

**Complexity:** O(n) average time and O(n) space for n members when key computation and hashing are constant-time; include any additional key-generation cost (e.g., sorting a string).

**Pitfalls:** Do not overwrite existing lists or add items only when creating a group. ToDictionary directly on duplicate keys throws; group first. If only the count is needed, use the frequency counting pattern (section 3) instead of storing all members.

### 15.2 Canonical key grouping — Group Anagrams

**Recognition:** Equivalent items have different representations; compute a standardized key so that equivalent items share the same group.

**Example:** "eat", "tea", "ate" all sort to "aet". Store the original strings, not their sorted copies.

**Template — [LC 49: Group Anagrams](https://leetcode.com/problems/group-anagrams/)**

```csharp
public IList<IList<string>> GroupAnagrams(string[] strs)
{
    var groups = new Dictionary<string, IList<string>>();

    foreach (string str in strs)
    {
        char[] chars = str.ToCharArray();
        Array.Sort(chars);
        string key = new string(chars);

        if (!groups.TryGetValue(key, out var group))
        {
            group = new List<string>();
            groups[key] = group;
        }

        group.Add(str);
    }

    return new List<IList<string>>(groups.Values);
}
```

**Complexity:** O(n + n*k*log(max(2,k))) average time, O(n*k + n) worst-case space including keys and group references, where n is word count and k is maximum word length. With a fixed lowercase alphabet, a character-frequency signature can avoid sorting; use an unambiguous representation of all counts as the key.

**Pitfalls:** The key must identify the full equivalence class without ambiguity. A raw array as a dictionary key uses reference equality by default, not content equality. Preserve repeated input words and handle empty strings.

### 15.3 Capacity-based grouping (batch and finalize)

**Recognition:** Group items by a key, but each group must have a specific capacity. Multiple completed groups can share the same key.

**Template — [LC 1282: Group the People](https://leetcode.com/problems/group-the-people-given-the-group-size-they-belong-to/)**

```csharp
public IList<IList<int>> GroupThePeople(int[] groupSizes)
{
    var result = new List<IList<int>>();
    var groups = new Dictionary<int, IList<int>>();

    for (int i = 0; i < groupSizes.Length; i++)
    {
        int size = groupSizes[i];

        if (!groups.TryGetValue(size, out var people))
        {
            people = new List<int>();
            groups[size] = people;
        }

        people.Add(i);

        if (people.Count == size)
        {
            result.Add(people);
            groups.Remove(size);
        }
    }

    return result;
}
```

**Remember:** Dictionary contains only pending groups. When a group reaches capacity, emit it and remove its entry. The next item with that key starts a new list. Each input index appears exactly once. The problem guarantees all groups can be completed; real batch-processing systems need a policy for incomplete batches.

**Example:** Sizes [2,2,2,2] produce two groups [0,1] and [2,3], not a single group of four.

**Pitfall:** Do not clear the emitted list; result holds a reference to it. Removing the dictionary entry preserves the emitted list. Use a fresh list for the next batch.

**Complexity:** O(n) average time, O(n) space including result and pending groups.

## Final revision checklist

| Question | Recall |
|---|---|
| Duplicate? | `!seen.Add(item)` |
| Exists without modifying? | `seen.Contains(item)` |
| Match only once? | `lookup.Remove(item)` |
| Count occurrences? | `TryGetValue` then increment |
| Small fixed alphabet? | `counts[c - 'a']++` |
| Equal frequencies? | All final balances zero |
| Enough supply? | No negative balance during consumption |
| First unique by position? | Count, then scan original input |
| Pair with target sum? | Look up `target - current` before inserting |
| Highest frequency? | Track running maximum |
| Strict majority? | Candidate + vote cancellation |
| Compare sorted collections? | Advance the smaller pointer; advance both on a match |
| Compare opposite ends? | Move inward while left < right; skip invalid items independently |
| Compact elements preserving order? | Read every element; advance write only for accepted elements |
| Merge sorted inputs in place? | Fill from the end; copy the larger remaining element |
| Target sum in sorted input? | Sum too small: left++; sum too large: right-- |
| Unique elements exclusive to one input? | `Except()` or `ExceptWith()` |
| Consistent one-to-one mapping? | Dictionary + HashSet of used targets |
| Fixed-length contiguous range? | Add incoming, process at size k, remove outgoing unconditionally |
| Longest valid contiguous range? | Expand, shrink until valid, update maximum |
| Shortest valid contiguous range? | Expand, while valid update minimum then shrink |
| Cumulative totals? | Running sum += current element |
| Equal sums on either side of index? | rightSum = totalSum - leftSum - nums[i]; compare before updating leftSum |
| Repeated immutable range sums? | Precompute n + 1 prefixes; prefix[right + 1] - prefix[left] |
| Count subarrays with exact target sum? | Seed frequency[0] = 1; add frequency[prefix - k] before incrementing frequency[prefix] |
| Longest balanced binary subarray? | Treat 0 as -1; seed firstSeen[0] = -1; preserve earliest index and maximize distance |
| Group actual items by shared key? | Create a list once per key; add every item |
| Group equivalent items with different representations? | Compute a canonical key; store original items |
| Groups with capacity limits? | Emit full group and remove pending entry; create a fresh list next time |

Before submitting: check input constraints, duplicate handling, mutation side effects, ordering, early-exit opportunities, and time/space complexity.
