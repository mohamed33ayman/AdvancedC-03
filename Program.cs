using System;
using System.Collections.Generic;
using System.Linq;

namespace AdvancedC03
{
    class Program
    {
        static void Main(string[] args)
        {
            Exercise1();
            Exercise2();
            Exercise3();
            Exercise4();
            Exercise5();


            Console.ReadKey();
        }

        //=========================================
        static void Exercise1()
        {
            Console.WriteLine("========== Exercise 1 ==========\n");

            List<int> grades = new List<int>
            {
                85,92,78,95,88,70,100,65
            };

            Console.WriteLine("Original Grades:");
            Console.WriteLine(string.Join(", ", grades));

            Console.WriteLine($"Count = {grades.Count}");
            Console.WriteLine($"First Grade = {grades.First()}");
            Console.WriteLine($"Last Grade = {grades.Last()}");

            grades.Sort();

            Console.WriteLine("\nSorted Grades:");
            Console.WriteLine(string.Join(", ", grades));

            int firstAbove90 = grades.First(g => g > 90);
            Console.WriteLine($"\nFirst Grade Above 90 = {firstAbove90}");

            var failing = grades.Where(g => g < 75);

            Console.WriteLine("\nFailing Grades:");
            Console.WriteLine(string.Join(", ", failing));

            grades.RemoveAll(g => g < 75);

            Console.WriteLine("\nAfter Removing Failing Grades:");
            Console.WriteLine(string.Join(", ", grades));

            Console.WriteLine($"\nAny Grade = 100 ? {grades.Contains(100)}");

            List<string> gradeStrings =
                grades.Select(g => $"Grade: {g}").ToList();

            Console.WriteLine("\nString List:");

            foreach (var item in gradeStrings)
                Console.WriteLine(item);

            Console.WriteLine();
        }

        //=========================================
        static void Exercise2()
        {
            Console.WriteLine("========== Exercise 2 ==========\n");

            SortedDictionary<int, string> leaderboard =
                new SortedDictionary<int, string>();

            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            Console.WriteLine("Leaderboard:");

            foreach (var item in leaderboard)
            {
                Console.WriteLine($"{item.Key} -> {item.Value}");
            }

            Console.WriteLine($"\nFirst Key = {leaderboard.First().Key}");
            Console.WriteLine($"First Value = {leaderboard.First().Value}");

            Console.WriteLine($"\nContains Score 500? {leaderboard.ContainsKey(500)}");

            if (leaderboard.TryGetValue(999, out string player))
                Console.WriteLine(player);
            else
                Console.WriteLine("Score 999 not found.");

            leaderboard.Remove(200);

            Console.WriteLine("\nAfter Removing Score 200:");

            foreach (var item in leaderboard)
            {
                Console.WriteLine($"{item.Key} -> {item.Value}");
            }

            Console.WriteLine();
        }

        //=========================================
        static void Exercise3()
        {
            Console.WriteLine("========== Exercise 3 ==========\n");

            Dictionary<string, string> phoneBook =
                new Dictionary<string, string>();

            phoneBook.Add("Ahmed", "1111");
            phoneBook.Add("Sara", "2222");
            phoneBook.Add("Ali", "3333");
            phoneBook.Add("Mona", "4444");

            phoneBook["John"] = "5555";

            phoneBook["Ahmed"] = "9999";

            try
            {
                phoneBook.Add("Ahmed", "8888");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            bool added = phoneBook.TryAdd("Ahmed", "7777");
            Console.WriteLine($"TryAdd Success? {added}");

            Console.WriteLine("\nSearching for Omar:");

            if (phoneBook.ContainsKey("Omar"))
                Console.WriteLine(phoneBook["Omar"]);
            else
                Console.WriteLine("Contact doesn't exist.");

            string number =
                phoneBook.GetValueOrDefault("Omar", "Not Found");

            Console.WriteLine($"Fallback Value = {number}");

            Console.WriteLine("\nKeys:");
            Console.WriteLine(string.Join(", ", phoneBook.Keys));

            Console.WriteLine("\nValues:");
            Console.WriteLine(string.Join(", ", phoneBook.Values));

            Console.WriteLine();
        }

        //=========================================
        static void Exercise4()
        {
            Console.WriteLine("========== Exercise 4 ==========\n");

            HashSet<string> emails =
                new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            Console.WriteLine($"Stored Emails Count = {emails.Count}");

            Console.WriteLine("Reason: HashSet ignores duplicates because it is case-insensitive.");

            HashSet<int> setA =
                new HashSet<int>() { 1, 2, 3, 4, 5 };

            HashSet<int> setB =
                new HashSet<int>() { 4, 5, 6, 7, 8 };

            var union = new HashSet<int>(setA);
            union.UnionWith(setB);

            Console.WriteLine("\nUnion:");
            Console.WriteLine(string.Join(", ", union));

            var intersect = new HashSet<int>(setA);
            intersect.IntersectWith(setB);

            Console.WriteLine("\nIntersection:");
            Console.WriteLine(string.Join(", ", intersect));

            var except = new HashSet<int>(setA);
            except.ExceptWith(setB);

            Console.WriteLine("\nExcept:");
            Console.WriteLine(string.Join(", ", except));

            HashSet<int> subset =
                new HashSet<int>() { 1, 2 };

            Console.WriteLine($"\nIs {{1,2}} subset of A? {subset.IsSubsetOf(setA)}");

            Console.WriteLine();
        }

        //=========================================
        static void Exercise5()
        {
            Console.WriteLine("========== Exercise 5 ==========\n");

            Queue<string> printer = new Queue<string>();

            printer.Enqueue("Report.pdf");
            printer.Enqueue("Invoice.pdf");
            printer.Enqueue("Letter.docx");
            printer.Enqueue("Resume.pdf");
            printer.Enqueue("Photo.jpg");

            Console.WriteLine("Queue:");

            foreach (var doc in printer)
                Console.WriteLine(doc);

            Console.WriteLine($"\nCount = {printer.Count}");

            Console.WriteLine($"Next Document = {printer.Peek()}");

            Console.WriteLine();

            while (printer.Count > 0)
            {
                Console.WriteLine($"Printing: {printer.Dequeue()}");
            }

            bool success = printer.TryDequeue(out string file);

            Console.WriteLine($"\nTryDequeue Success? {success}");

            Console.WriteLine();
        }

        //=========================================
       
    }
}