//using System;
//using System.Collections.Generic;
//using System.Text;

//// -------------------------------------------------------------
//// 1. PRACTICE: params ReadOnlySpan<T>
//// -------------------------------------------------------------
//class MetricLogger
//{
//	// Params works with ReadOnlySpan<T> without allocating an array on the heap
//	public static void LogScores(string label, params ReadOnlySpan<int> scores)
//	{
//		Console.WriteLine($"--- {label} ---");
//		int sum = 0;
//		foreach (int score in scores)
//		{
//			sum += score;
//		}
//		Console.WriteLine($"Total: {sum}, Count: {scores.Length}");
//	}
//}

//// -------------------------------------------------------------
//// MAIN EXECUTION
//// -------------------------------------------------------------
//class Program
//{
//	static void Main()
//	{
//		// Test 1: params collections
//		MetricLogger.LogScores("Params Collection", 10, 10, 10, 20, 30, 40);
//	}
//}

