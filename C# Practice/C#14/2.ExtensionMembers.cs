//using System;
//using System.Linq;

//// Extending System.DateTime with extension properties and static members
////public extension TimeExtensions for DateTime
////{
////	// Extension Property
////	public bool IsWeekend => this.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

////	// Extension Static Member
////	public static DateTime Tomorrow => DateTime.Today.AddDays(1);
////}

////// Usage:
////DateTime today = DateTime.Now;
////bool restDay = today.IsWeekend; // Used like a normal property!
////DateTime nextDay = DateTime.Tomorrow; // Used like a static property!

//// In C# 14, extension blocks MUST be placed inside a static class
//public static class StringExtensions
//{
//	extension(string str)
//	{
//		// 1. Instance Extension Block: Takes a receiver parameter ('str')
//		// TODO: Implement instance property 'IsPalindrome' (bool)
//		// Hint: You can access 'str' directly inside here!
//		public bool IsPalindrome
//		{
//			get
//			{
//				if (string.IsNullOrWhiteSpace(str)) return false;

//				// Using a Func delegate inside the getter
//				Func<char, char> normalize = char.ToLowerInvariant;

//				// Or using a Local Function
//				bool Matches(int left, int right) => normalize(str[left]) == normalize(str[right]);

//				int i = 0, j = str.Length - 1;
//				while (i < j)
//				{
//					if (!Matches(i, j)) return false;
//					i++;
//					j--;
//				}
//				return true;
//			}
//		}


//		// 2. Static Extension Block: Type only, no parameter name
//		// TODO: Implement static property 'DefaultPlaceholder' (string) -> returns "[EMPTY]"
//		public static string DefaultPlaceholder => "[EMPTYYYYY]";

//	}
//}




//// ============================================================================
//// TEST SUITE
//// ============================================================================
//class Program
//{
//	static void Main()
//	{
//		Console.WriteLine("--- Testing C# 14 Extension Members ---\n");

//		// Test 1: Instance Extension Property
//		string word1 = "Racecar";
//		string word2 = "DotNet";

//		Console.WriteLine($"Is '{word1}' a palindrome? {word1.IsPalindrome}"); // Expected: True
//		Console.WriteLine($"Is '{word2}' a palindrome? {word2.IsPalindrome}"); // Expected: False

//		// Test 2: Static Extension Property
//		Console.WriteLine($"\nStatic Placeholder: {string.DefaultPlaceholder}"); // Expected: [EMPTY]
//	}
//}