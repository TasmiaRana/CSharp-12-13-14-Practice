//using System;
//using System.Security.Principal;
//class Program
//{
//	static void Main()
//	{

//		Console.WriteLine("=== C# 12 Default Lambda Parameters Demo ===\n");

//		// -------------------------------------------------------------
//		// 1. Basic Example: Logging Lambda with Default Level
//		// -------------------------------------------------------------
//		// In C# 12, lambda parameters can have default values (e.g., level = "INFO")
//		var log = (string message, string level = "INFO") =>
//			Console.WriteLine($"[{level.ToUpper()}] {message}");

//		// Calling without passing the optional parameter (uses default "INFO")
//		log("Database connection established.");

//		// Calling with explicit parameter override
//		log("High CPU usage detected!", "WARNING");
//		log("Failed to process transaction.", "ERROR");


//		// -------------------------------------------------------------
//		// 2. Practical Example: Price Calculator with Default Rates
//		// -------------------------------------------------------------
//		// Multiple default parameters in a multi-line lambda expression
//		var calculatePrice = (decimal price, decimal discountRate = 0.10m, decimal taxRate = 0.05m) =>
//		{
//			decimal priceAfterDiscount = price - (price * discountRate);
//			decimal finalPrice = priceAfterDiscount + (priceAfterDiscount * taxRate);
//			return finalPrice;
//		};

//		Console.WriteLine("\n--- Price Calculations ---");
//		// Uses default 10% discount and 5% tax
//		Console.WriteLine($"Default rates (10% disc, 5% tax) on $100 : ${calculatePrice(100m):F2}");

//		// Overrides discount to 20%, uses default 5% tax
//		Console.WriteLine($"Custom discount (20%) on $100             : ${calculatePrice(100m, 0.20m):F2}");

//		// Overrides both discount (20%) and tax (8%)
//		Console.WriteLine($"Custom discount & tax (20%, 8%) on $100   : ${calculatePrice(100m, 0.20m, 0.08m):F2}");


//		// -------------------------------------------------------------
//		// 3. Combining with Named Arguments
//		// -------------------------------------------------------------
//		var formatUser2 = (string name, string role = "User", bool isActive = true) =>
//			$"User: {name,-10} | Role: {role,-10} | Status: {(isActive ? "Active" : "Inactive")}";

//		Console.WriteLine("\n--- User Formatting with Named Arguments ---");
//		Console.WriteLine(formatUser2("Alice"));              // Uses defaults for role & isActive
//		Console.WriteLine(formatUser2("Bob", "User", false)); // Pass all 3 positionally
//		Console.WriteLine(formatUser2("Charlie", "Admin"));   // Override role, use default isActive


//		// Tasmia Example

//		var calculateTotal = (decimal price, decimal discountPercent = 10m, decimal shippingFee = 5m) =>
//		{
//			return price - (price * discountPercent / 100) + shippingFee;
//		};

//		Console.WriteLine($"Result 1: {calculateTotal(100m)}");
//		Console.WriteLine($"Result 2: {calculateTotal(100m, 20m)}");
//		Console.WriteLine($"Result 3: {calculateTotal(100m, 20m, 0m)}");

//		//try to call
//		//using named arguments to skip discountPercent, what happens and why?
//		//Answer: It feels like the lambda deosnt recognize  the shippingFee parameter as a named argument, so it throws an error.
//		//This is because the lambda parameters are positional, and named arguments are not supported in this context.
//		//To use named arguments, you would need to define a method instead of a lambda expression. 
//		//calculateTotal(100m, shippingFee: 0m);

//	}
//}