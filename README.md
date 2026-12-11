## When to Use `HashSet<T>` vs. `Dictionary<TKey, TValue>`

* **Use `Dictionary<int, int>` (Recommended):** When you need to return the indices of the two numbers (standard LeetCode Two Sum).
* **Use `HashSet<int>`:** When you only need to return `true`/`false` (e.g., "Does a pair exist?") or return the actual numbers instead of their positions.

## 1. Membership Tracking — HashSet<T>

A `HashSet<T>` stores unique elements and provides efficient membership checking.

### When to use
- Detect duplicates.
- Check whether an element exists or has been seen before.
- Find common or unique elements between collections.
- Element frequency and ordering are not important.

### Essential methods

| Method | Purpose |
|---|---|
| `Add(item)` | Returns `true` if added, `false` if already present |
| `Contains(item)` | Checks whether an element exists |
| `Remove(item)` | Removes an element |
| `Count` | Number of unique elements |
| `SetEquals(other)` | Checks whether two sets contain the same elements |

### Pattern — Duplicate Detection (LC 217)

```csharp
var seen = new HashSet<int>();

foreach (var num in nums)
{
    if (!seen.Add(num))
        return true;
}

return false;
```

**Key idea:** If `Add()` returns `false`, the element has already been encountered. No separate `Contains()` check is required.

### Complexity
- Add, Contains, Remove: O(1) average (Add amortized).
- Processing n elements: O(n) average.
- Auxiliary space: O(n) worst case.

### Key takeaways
- Stores unique elements only.
- Does not preserve frequency information.
- Avoid using a dictionary when its associated value is unnecessary.
- Supports early termination when detecting duplicates.

**Rule of thumb:** When the requirement is "Have I seen this element before?", consider a HashSet.

## 2. Frequency Array Pattern (Direct Addressing)

A frequency array stores the occurrence count of each element using its corresponding array index.

### When to use
- Possible keys belong to a small, known, fixed range.
- Need to count occurrences or compare frequencies.
- Want to avoid dictionary hashing and memory overhead.

### Character-to-index mapping

In C#, characters have underlying numeric Unicode values.

```csharp
'a' - 'a' // 0
'b' - 'a' // 1
'c' - 'a' // 2
'z' - 'a' // 25
```

Subtracting `'a'` maps lowercase English letters to indexes 0–25.

### Basic frequency counting

```csharp
int[] counts = new int[26];

foreach (char c in s)
{
    counts[c - 'a']++;
}
```

Example: `s = "aabac"`

```text
Character:  a  b  c  d  ... z
Index:      0  1  2  3  ... 25
Frequency: [3, 1, 1, 0, ... 0]
```

### Frequency comparison — Valid Anagram (LC 242)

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

**Key idea:** Increment frequencies for the first collection and decrement for the second. If all frequencies become zero, both collections contain identical elements with identical frequencies.

### Common use cases

| Key range | Frequency array |
|---|---|
| Lowercase English letters | `int[26]` |
| Digits 0–9 | `int[10]` |
| ASCII characters | `int[128]` |
| Numbers 0–100 | `int[101]` |

### Time and space complexity

- Building frequency array: O(n)
- Individual lookup/update: O(1)
- Comparing frequencies: O(k)
- Total time: O(n + k)
- Auxiliary space: O(k)

Where `n` is the input size and `k` is the range of possible keys.

For a fixed range of 26 characters:
- **Time: O(n)**
- **Space: O(1)**

### Frequency Array vs Dictionary

| Frequency Array | Dictionary |
|---|---|
| Direct index access | Hash-based access |
| Small, fixed key range | Dynamic or sparse key range |
| Lower memory overhead | Higher memory overhead |
| No hashing or resizing | Hashing and possible resizing |

### Key takeaways

- `HashSet<T>` → Track existence.
- `Dictionary<T, int>` → Track frequency for arbitrary keys.
- `int[]` → Track frequency for a small, fixed key range.
- Always verify input constraints before choosing a frequency array.
- Negative frequencies during a combined increment/decrement loop are valid; check final frequencies after processing both inputs.

**Rule of thumb:** When keys can be efficiently mapped to a small, contiguous range of integer indexes, consider a frequency array before a dictionary.

## 3. Frequency Array Pattern (Direct Addressing)

A frequency array stores the occurrence count of each element using its corresponding array index.

### When to use
- Possible keys belong to a small, known, fixed range.
- Need to count occurrences or compare frequencies.
- Want to avoid dictionary hashing and memory overhead.

### Character-to-index mapping

In C#, characters have underlying numeric Unicode values.

```csharp
'a' - 'a' // 0
'b' - 'a' // 1
'c' - 'a' // 2
'z' - 'a' // 25
```

Subtracting `'a'` maps lowercase English letters to indexes 0–25.

### Basic frequency counting

```csharp
int[] counts = new int[26];

foreach (char c in s)
{
    counts[c - 'a']++;
}
```

Example: `s = "aabac"`

```text
Character:  a  b  c  d  ... z
Index:      0  1  2  3  ... 25
Frequency: [3, 1, 1, 0, ... 0]
```

### Frequency comparison — Valid Anagram (LC 242)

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

**Key idea:** Increment frequencies for the first collection and decrement for the second. If all frequencies become zero, both collections contain identical elements with identical frequencies.

### Common use cases

| Key range | Frequency array |
|---|---|
| Lowercase English letters | `int[26]` |
| Digits 0–9 | `int[10]` |
| ASCII characters | `int[128]` |
| Numbers 0–100 | `int[101]` |

### Time and space complexity

- Building frequency array: O(n)
- Individual lookup/update: O(1)
- Comparing frequencies: O(k)
- Total time: O(n + k)
- Auxiliary space: O(k)

Where `n` is the input size and `k` is the range of possible keys.

For a fixed range of 26 characters:
- **Time: O(n)**
- **Space: O(1)**

### Frequency Array vs Dictionary

| Frequency Array | Dictionary |
|---|---|
| Direct index access | Hash-based access |
| Small, fixed key range | Dynamic or sparse key range |
| Lower memory overhead | Higher memory overhead |
| No hashing or resizing | Hashing and possible resizing |

### Key takeaways

- `HashSet<T>` → Track existence.
- `Dictionary<T, int>` → Track frequency for arbitrary keys.
- `int[]` → Track frequency for a small, fixed key range.
- Always verify input constraints before choosing a frequency array.
- Negative frequencies during a combined increment/decrement loop are valid; check final frequencies after processing both inputs.

**Rule of thumb:** When keys can be efficiently mapped to a small, contiguous range of integer indexes, consider a frequency array before a dictionary.

## 4. Complement Lookup Pattern — Dictionary

Find a matching element by calculating the required value instead of repeatedly searching a collection.

### When to use
- Finding pairs that satisfy a target sum.
- Finding complementary or matching elements.
- Retrieving associated indexes or values.
- Eliminating nested searches.

### Core idea

```csharp
int complement = target - current;
```

Instead of searching for both numbers, calculate the missing number and check whether it has already been encountered.

### Pattern — Two Sum (LC 1)

```csharp
public int[] TwoSum(int[] nums, int target)
{
    var lookup = new Dictionary<int, int>();

    for (int i = 0; i < nums.Length; i++)
    {
        int complement = target - nums[i];

        if (lookup.TryGetValue(complement, out var index))
        {
            return new int[] { index, i };
        }

        lookup[nums[i]] = i;
    }

    return Array.Empty<int>();
}
```

### Complexity
- Time: O(n) average.
- Auxiliary space: O(n) worst case.
- Lookup: O(1) average.

### Key takeaways
- Key represents the number.
- Value represents the original index.
- Search before inserting to avoid matching an element with itself.
- Handles duplicate numbers.
- Supports early termination.
- Use HashSet if only existence matters.
- Use Dictionary if associated information is required.

**Rule of thumb:** When searching for a pair that satisfies a relationship, calculate the required complement and use a hash-based lookup instead of a nested loop.

## 5. Boyer-Moore Majority Vote Algorithm

## Overview

An efficient algorithm to find the majority element in a collection using **O(n) time and O(1) space**, without using a Dictionary, HashSet, or sorting.

A majority element appears more than `n / 2` times in a collection.

**Example:** LeetCode 169 — Majority Element.

## Core Concept — Pairwise Cancellation

The algorithm maintains two variables:

- `candidate`: Potential majority element.
- `count`: Remaining vote balance after cancellations.

For every element:

1. If `count == 0`, select the current element as the new candidate.
2. If the element matches the candidate, increment `count`.
3. Otherwise, decrement `count`.
4. Return the final candidate.

## C# Implementation

```csharp
public int MajorityElement(int[] nums)
{
    int candidate = 0;
    int count = 0;

    foreach (var num in nums)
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

## Dry Run

Input: `[2, 2, 1, 1, 1, 2, 2]`

| Element | Candidate | Count |
|---|---|---|
| 2 | 2 | 1 |
| 2 | 2 | 2 |
| 1 | 2 | 1 |
| 1 | 2 | 0 |
| 1 | 1 | 1 |
| 2 | 1 | 0 |
| 2 | 2 | 1 |

**Output:** `2`

## Why It Works

Each pair of different elements cancels each other out.

Since the majority element occurs more than all other elements combined, it cannot be completely eliminated through pairwise cancellation.

## Complexity

- Time: O(n)
- Auxiliary space: O(1)
- Single pass when majority is guaranteed.
- No additional collections.
- Does not modify the input.

## Important Considerations

- `count` represents the remaining vote balance, NOT the actual frequency.
- A majority element must occur strictly more than `n / 2` times.
- Majority element and most frequent element are not necessarily the same.
- If a majority element is not guaranteed, perform a second pass to verify the candidate's actual frequency.

```csharp
int frequency = 0;

foreach (var num in nums)
{
    if (num == candidate)
        frequency++;
}

bool isMajority = frequency > nums.Length / 2;
```

## Comparison

| Approach | Time | Space |
|---|---|---|
| Frequency Dictionary | O(n) average | O(n) |
| Sorting | O(n log n) | O(log n) |
| Boyer-Moore | O(n) | O(1) |

## Rule of Thumb

- **Find the most frequent element:** Frequency Dictionary.
- **Find an element occurring more than n/2 times:** Boyer-Moore.
- **Track whether an element exists:** HashSet.

**Key pattern:** Candidate selection + pairwise cancellation.

**Mental model:** When opposing votes cancel each other, the true majority survives.

## 6. Two-Pass Frequency Lookup Pattern

### When to use

- Find the first unique element.
- Find the first repeating element by original position.
- Find elements that satisfy a frequency condition.
- Preserve original ordering while using frequency information.

### Core idea

**Pass 1:** Build a frequency array or dictionary.

**Pass 2:** Iterate over the original collection and evaluate the frequency condition.

### Example — First Unique Character (LC 387)

```csharp
public int FirstUniqChar(string s)
{
    int[] counts = new int[26];

    foreach (char c in s)
    {
        counts[c - 'a']++;
    }

    for (int i = 0; i < s.Length; i++)
    {
        if (counts[s[i] - 'a'] == 1)
            return i;
    }

    return -1;
}
```

### Complexity

- Time: O(n)
- Space: O(1) for a fixed-range frequency array.
- Space: O(k) for a frequency dictionary.

### Key takeaways

- Frequency `== 1`: Unique element.
- Frequency `> 1`: Repeated element.
- Frequency array: Small, fixed key range.
- Frequency dictionary: Arbitrary or sparse key range.
- Iterate over the original collection when ordering matters.
- Two consecutive O(n) loops still give O(n) complexity.

**Rule of thumb:** When a requirement depends on both frequency and original ordering, consider the two-pass frequency lookup pattern.
