/*
 * CSC180 Week09 Programming Assignment
 * #1 - Exercise 7.5. The point of this exercise is to explore types and fill in some of 
 * the details that aren't covered in the chapter.
 */

using System;

namespace CSC180Week09
{
    class Program
    {
        static void Main(string[] args)
        {
            bool b = true;
            char c = 'c';
            int i = 3;
            string s = "Hi";
            //Console.WriteLine(b + b);
            //Console.WriteLine(b + c);
            //Console.WriteLine(b + i);
            Console.WriteLine($"boolean + string = {b + s} (data type: {(b + s).GetType()})");

            //Console.WriteLine(c + b);
            Console.WriteLine($"char + char = {c + c} (data type: {(c + c).GetType()})");
            Console.WriteLine($"char + int = {c + i} (data type: {(c + i).GetType()})");
            Console.WriteLine($"char + string = {c + s} (data type: {(c + s).GetType()})");

            //Console.WriteLine(i + b);
            Console.WriteLine($"int + char = {i + c} (data type: {(i + c).GetType()})");
            Console.WriteLine($"int + int = {i + i} (data type: {(i + i).GetType()})");
            Console.WriteLine($"int + string = {i + s} (data type: {(i + s).GetType()})");

            Console.WriteLine($"string + boolean = {s + b} (data type: {(s + b).GetType()})");
            Console.WriteLine($"string + char = {s + c} (data type: {(s + c).GetType()})");
            Console.WriteLine($"string + int = {s + i} (data type: {(s + i).GetType()})");
            Console.WriteLine($"string + string = {s + s} (data type: {(s + s).GetType()})");
        }
    }
}

