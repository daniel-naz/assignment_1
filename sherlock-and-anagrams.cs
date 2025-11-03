using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'sherlockAndAnagrams' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts STRING s as parameter.
     */

    public static int sherlockAndAnagrams(string s)
    {
        bool AreAnagram(string s, int i, int len, int j)
        {
            int[] cnt = new int[26];
            int end1 = i + len, end2 = j + len;

            // count letters in both substrings simultaneously
            for (int a = i, b = j; a < end1; a++, b++)
            {
                cnt[s[a] - 'a']++;
                cnt[s[b] - 'a']--;
            }

            for (int k = 0; k < 26; k++)
                if (cnt[k] != 0) return false;

            return true;
        }
        
        int n = s.Length;
        int total = 0;

        for (int len = 1; len < n; len++)
        {
            for (int i = 0; i + len <= n; i++)
            {
                for (int j = i + 1; j + len <= n; j++)
                {
                    if (AreAnagram(s, i, len, j)) total++;
                }
            }
        }
        return total;
    }
}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int q = Convert.ToInt32(Console.ReadLine().Trim());

        for (int qItr = 0; qItr < q; qItr++)
        {
            string s = Console.ReadLine();

            int result = Result.sherlockAndAnagrams(s);

            textWriter.WriteLine(result);
        }

        textWriter.Flush();
        textWriter.Close();
    }
}