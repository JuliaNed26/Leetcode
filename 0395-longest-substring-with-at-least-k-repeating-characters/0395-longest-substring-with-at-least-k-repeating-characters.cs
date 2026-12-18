public class Solution {
    public int LongestSubstring(string s, int k) {
        return GetLongestStr(0, s.Length, s, k);
    }

    private int GetLongestStr(int start, int end, string s, int k)
    {
        var frequency = Enumerable.Range(0,26).Select(_ => new List<int>(26)).ToArray();
        for(int i = start; i < end; i++)
        {
            frequency[s[i] - 'a'].Add(i);
        }

        var separators = frequency.Where(f => f.Count < k).SelectMany(f => f).OrderBy(f => f).ToList();
        if(separators.Count == 0)
        {
            return end - start;
        }

        separators.Add(end);
        var max = 0;
        foreach(var sep in separators)
        {
            max = Math.Max(max, GetLongestStr(start, sep, s, k));
            start = sep + 1;
        }

        return max;
    }
}