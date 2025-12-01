using System;

namespace Find_Longest_Word_in_Given_Line
{
    internal class Program
    {

        public static string LongestWordInSentence(string str)
        {
            if (String.IsNullOrEmpty(str))
            {
                return null;
            }

            string word = "";
            int i = 0;
            int maxLength = 0;

            while (i < str.Length)
            {
                if (str[i] == ' ')
                {
                    i++;
                    continue;
                }

                string curr = "";
                int j = i;
                while ((j < str.Length) && (str[j] != ' '))
                {
                    curr += str[j];
                    j++;
                }

                if (curr.Length > maxLength)
                {
                    maxLength = curr.Length;
                    word = curr;
                }

                i = j;
            }

            return word;
        }
        static void Main(string[] args)
        {
            string str = Console.ReadLine();

            string res = LongestWordInSentence(str);

            Console.WriteLine(res);
        }
    }
}
