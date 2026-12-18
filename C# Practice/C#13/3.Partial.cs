//using C__Practice.C_13;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace C__Practice.C_13
//{
//	// -------------------------------------------------------------
//	// 3. PRACTICE: Partial Properties
//	// -------------------------------------------------------------
//	public partial class UserProfile
//	{
//		// Signature declaration (e.g., generated or contract definition)
//		public partial string Username { get; set; }
//	}

//	public partial class UserProfile
//	{
//		private string _username = string.Empty;

//		// Implementation declaration
//		public partial string Username
//		{
//			get => _username;
//			set => _username = value?.Trim() ?? throw new ArgumentNullException(nameof(value));
//		}
//	}

//}

//// -------------------------------------------------------------
//// MAIN EXECUTION
//// -------------------------------------------------------------
//class Program
//{
//	static void Main()
//	{
//		// Test 3: Partial properties
//		var user = new UserProfile { Username = "  Alice  HAHAH  " };
//		Console.WriteLine($"Partial Example using Username: '{user.Username}'");
//	}
//}
