//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace CSharpPractice.CSharp12
//{
//    class Program
//    {
//        static void Main()
//        {
//			// Unified collection syntax, square brackets can be used to create arrays, lists, and spans

//			int[] array = [1, 2, 3];
//            List<string> list = ["Alpha", "Beta"];
//            Span<int> span = [10, 20, 30];

//            // Combining collections using spread operator [..]
//            int[] batch1 = [1, 2];
//            int[] batch2 = [3, 4];
//            int[] combined = [.. batch1, .. batch2, 5, 6, 7, 99]; // Result: [1, 2, 3, 4, 5, 6]

//            for (int i = 0; i<combined.Length; i++)
//            {
//                Console.Write($"{combined[i]} ");
//            }
//        }
//    }
//}