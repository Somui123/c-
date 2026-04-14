using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modul1PD25
{
    internal class Program
    {

        delegate string MyCOMPUCTERDOWN(string text);

        static string ToUpperCase(string text)
        {
            return text.ToUpper();
        }

        static string CountChars(string text)
        {
            return $"Char: {text.Length}";
        }

        static string CountWords(string text)
        {
            var words = text.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return $"Words: {words.Length}";
        }

        static void ProcessFile(string inputPath, string outputPath, MyCOMPUCTERDOWN operation)
        {
            var lines = File.ReadAllLines(inputPath);

            List<string> results = new List<string>();

            foreach (var line in lines)
            {
                results.Add(operation(line));
            }

            results.Add("--------");

            File.AppendAllLines(outputPath, results);
        }

        static void Main()
        {
            string inputPath = "D:\\project\\ConsoleApp1\\ConsoleApp1\\bin\\Debug\\textPD25.txt";
            string outputPath = "D:\\project\\ConsoleApp1\\ConsoleApp1\\bin\\Debug\\resultPD25.txt";

            ProcessFile(inputPath, outputPath, ToUpperCase);
            ProcessFile(inputPath, outputPath, CountChars);
            ProcessFile(inputPath, outputPath, CountWords);
        }
    }
}
