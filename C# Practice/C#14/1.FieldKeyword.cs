
//// BEFORE: Traditional C# (Boilerplate private field)
////public class Product
////{
////	// 1) Compiler creates a hidden backing field automatically (here okay cause no validation is needed)
////	//public string Name { get; set; } 

////	// 2) Traditional C# (Boilerplate private field) where we need to validate the value before setting it
////	private string _name = string.Empty;
////	public string Name
////	{
////		get => _name;
////		set => _name = !string.IsNullOrWhiteSpace(value)
////			? value.Trim()
////			: throw new ArgumentException("Name cannot be empty");
////	}

////}

//// AFTER C# 14: field keyword
////public class Paris
////{
////	// 'field' references the underlying compiler-generated backing field directly
////	public string Name
////	{
////		get => field;
////		set => field = !string.IsNullOrWhiteSpace(value)
////			? value.Trim()
////			: throw new ArgumentException("Name cannot be empty");
////	}
////}

//// ************** BEFORE: TRADITIONAL C# 13 CODE (To be refactored to C# 14)
////public class BankAccount
////{
////	private string _accountNumber = "UNKNOWN";
////	private decimal _balance;

////	public string AccountNumber
////	{
////		get => _accountNumber;
////		set => _accountNumber = value.StartsWith("ACC-")
////			? value
////			: throw new ArgumentException("Account number must start with 'ACC-'");
////	}

////	public decimal Balance
////	{
////		get => _balance;
////		set => _balance = value >= 0
////			? value
////			: throw new InvalidOperationException("Balance cannot be negative");
////	}
////}

//// ************** AFTER: REFACTORING DONE IN C# 14
//public class BankAccount
//{

//	// Value introduced in c# 10
//	// To see the data passed in the class, like a = 500, value is 500 here!
//	public string AccountNumber
//	{
//		get => field;
//		set => field = string.IsNullOrEmpty(value) ? "UNKNOWN"
//			: value.StartsWith("ACC-") ? value
//			: throw new ArgumentException("Account number must start with 'ACC-'");
//	}

//	public decimal Balance
//	{
//		get => field;
//		set => field = value >= 0
//			? value
//			: throw new InvalidOperationException("Balance cannot be negative");
//	}
//}

//class Program
//{
//	static void Main()
//	{
//		var account = new BankAccount();

//		// Test 1: Valid Account Number
//		account.AccountNumber = "ACC-98765";
//		Console.WriteLine($"Account Number: {account.AccountNumber}"); // Output: ACC-98765

//		// Test 2: Valid Balance Deposit
//		account.Balance = 500.00m;
//		Console.WriteLine($"Current Balance: ${account.Balance}"); // Output: $500.00

//		// Test 3: Invalid Account Number Validation
//		try
//		{
//			account.AccountNumber = "INVALID-123";
//		}
//		catch (ArgumentException ex)
//		{
//			Console.WriteLine($"Caught Expected Error: {ex.Message}");
//		}

//		// Test 4: Negative Balance Validation
//		try
//		{
//			account.Balance = -100.00m;
//		}
//		catch (InvalidOperationException ex)
//		{
//			Console.WriteLine($"Caught Expected Error: {ex.Message}");
//		}
//	}
//}
