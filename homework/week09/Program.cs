using System;

namespace Test1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test.Run();
        }
    }
    class Test
    {
        public static void Run()
        {
            string[,] table = new string[5, 5];
            string[] types = { "", "bool", "char", "int", "string" };

            // Fill header row and column
            for (int i = 1; i < 5; i++)
            {
                table[0, i] = types[i];
                table[i, 0] = types[i];
            }

            // Fill table cells
            table[1, 1] = "Illegal";
            table[1, 2] = "Illegal";
            table[1, 3] = "Illegal";
            table[1, 4] = "Concat (string)";

            table[2, 1] = "Illegal";
            table[2, 2] = "Add (int)";
            table[2, 3] = "Add (int)";
            table[2, 4] = "Concat (string)";

            table[3, 1] = "Illegal";
            table[3, 2] = "Add (int)";
            table[3, 3] = "Add (int)";
            table[3, 4] = "Concat (string)";

            table[4, 1] = "Concat (string)";
            table[4, 2] = "Concat (string)";
            table[4, 3] = "Concat (string)";
            table[4, 4] = "Concat (string)";

            // Print the table
            Console.WriteLine("Result of a + b (operation and result type):\n");
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    string cell = table[i, j] ?? "";
                    Console.Write(cell.PadRight(18));
                }
                Console.WriteLine();
            }

            // Demonstrate the char increment puzzler
            Console.WriteLine("\nchar x = 'A'; x++; // Legal");
            char x = 'A';
            x++;
            Console.WriteLine("x after x++: " + x);

            Console.WriteLine("char x = 'A'; x = x + 1; // Error: Cannot implicitly convert type 'int' to 'char'");
            // char x2 = 'A';
            // x2 = x2 + 1; // Uncommenting this line will cause a compile error
        }
    }
}