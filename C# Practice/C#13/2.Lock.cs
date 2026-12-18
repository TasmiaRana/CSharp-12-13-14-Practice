
//// -------------------------------------------------------------
//// 2. PRACTICE: System.Threading.Lock
//// -------------------------------------------------------------
//class SafeCounter
//{
//	// Dedicated Lock type instead of 'private readonly object _gate = new();'
//	private readonly Lock _gate = new();
//	private int _count;

//	public void Increment()
//	{
//		// Compiler automatically utilizes System.Threading.Lock's EnterScope()
//		lock (_gate)
//		{
//			_count++;
//		}
//	}

//	public int Value
//	{
//		get
//		{
//			lock (_gate)
//			{
//				return _count;
//			}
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
//		// Test 2: System.Threading.Lock
//		var counter = new SafeCounter();
//		counter.Increment();
//		counter.Increment();
//		counter.Increment();
//		counter.Increment();
//		Console.WriteLine($"Safe Counter Value using Lock: {counter.Value}");
//	}
//}

