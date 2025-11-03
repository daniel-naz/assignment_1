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
     * Complete the 'timeInWords' function below.
     *
     * The function is expected to return a STRING.
     * The function accepts following parameters:
     *  1. INTEGER h
     *  2. INTEGER m
     */

    public static string timeInWords(int h, int m)
    {
        string[] num = {
            "", "one","two","three","four","five","six","seven","eight","nine","ten",
            "eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen",
            "eighteen","nineteen","twenty","twenty one","twenty two","twenty three",
            "twenty four","twenty five","twenty six","twenty seven","twenty eight",
            "twenty nine"
        };

        if (m == 0)  return num[h] + " o' clock";
        if (m == 15) return "quarter past " + num[h];
        if (m == 30) return "half past " + num[h];
        if (m == 45) return "quarter to " + num[h == 12 ? 1 : h + 1];

        if (m < 30)
        {
            return num[m] + (m == 1 ? " minute past " : " minutes past ") + num[h];
        }
        else
        {
            int mm = 60 - m;
            int nextH = (h == 12) ? 1 : h + 1;
            return num[mm] + (mm == 1 ? " minute to " : " minutes to ") + num[nextH];
        }
    }
}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int h = Convert.ToInt32(Console.ReadLine().Trim());

        int m = Convert.ToInt32(Console.ReadLine().Trim());

        string result = Result.timeInWords(h, m);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
