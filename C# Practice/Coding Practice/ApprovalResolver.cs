
using System.Collections;
using System.Data;
using System.Reflection;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;


//Welcome to problem #2! I'm ready to act as your interviewer. I will evaluate your approach and point out
//edge cases, but I won't write any of the code for you.

//### **Problem Setup: Organizational Hierarchy & Approval Path Resolver**

//You are building an approval engine for an enterprise ERP system. When an employee submits a budget request,
//the system must traverse up their management reporting line to find the first manager with a sufficient approval limit.

//### **Specific Rules & Edge Cases**

//1. * *Traversal Path: **Start checking from the employee's **direct manager** (`ManagerId`), then their manager's manager, 
//moving up the chain until you find a manager whose `ApprovalLimit >= amount`.

//2. **Missing Employee / Manager:**Throw a custom `EmployeeNotFoundException` if either the initial `employeeId` 
//or any `ManagerId` along the chain cannot be retrieved from `IEmployeeRepository`.

//3. **Exceeded Limits:**Throw a custom `ApprovalLimitExceededException` if you reach the top of the 
//chain (`ManagerId == null`) and no manager's limit meets or exceeds `amount`.

//4. **Cycle Detection:**Data corruptions can create reporting loops (e.g., Employee 1 reports to 2, 
//2 reports to 3, 3 reports to 1). If a cycle is detected during traversal, throw a custom `CyclicReportingException`.

//Take a look at the requirements. Before or alongside writing your code, feel free to share:

//*Will you use an **iterative** or **recursive** approach?
//* How do you plan to detect cycles efficiently during traversal?

//Whenever you're ready, draft your `ApprovalResolver` implementation and the custom exceptions!

public class EmployeeNotFoundException : Exception
{
	public EmployeeNotFoundException(string message) : base(message) { }
}

public class ApprovalLimitExceededException : Exception
{
	public ApprovalLimitExceededException(string message) : base(message) { }
}

public class CyclicReportingException : Exception
{
	public CyclicReportingException(string message) : base(message) { }
}

public class Employee
{
	public int Id { get; set; }
	public string Name { get; set; }
	public decimal ApprovalLimit { get; set; }
	public int? ManagerId { get; set; } // null indicates top-level executive (e.g., CEO)
}

public interface IEmployeeRepository
{
	// Returns null if the employee or manager does not exist
	public Employee GetById(int id);
}

class EmployeeRepository : IEmployeeRepository
{
	IEmployeeRepository _repository;
	List<Employee> _employees;

	public EmployeeRepository(IEmployeeRepository repository)
	{
		_employees = new();
		_repository = repository;
	}
	public Employee GetById(int id)
	{
		if (_employees.Count == 0) return null;
		return _employees.FirstOrDefault(e => e.Id == id);
	}
}

public interface IApprovalResolver
{
	Employee FindApprover(int employeeId, decimal amount);
}

public class ApprovalResolver : IApprovalResolver
{
	private readonly IEmployeeRepository _employeeRepository;

	public ApprovalResolver(IEmployeeRepository repository)
	{
		_employeeRepository = repository;
	}

	public Employee FindApprover(int employeeId, decimal amount)
	{
		Employee current = _employeeRepository.GetById(employeeId);
		if (current == null)
		{
			throw new EmployeeNotFoundException($"Employee with ID {employeeId} was not found.");
		}
		HashSet<int> visitIds = new HashSet<int> { employeeId };

		while (current.ManagerId != null)
		{
			int managerId = current.ManagerId.Value;
			if (!visitIds.Add(managerId))
			{
				throw new CyclicReportingException("Cycle detected in reporting tree");
			}

			current = _employeeRepository.GetById(managerId);
			if (current == null)
			{
				throw new EmployeeNotFoundException($"Employee with ID {managerId} was not found.");
			}

			if (current.ApprovalLimit >= amount)
			{
				return current;
			}
		}
		throw new ApprovalLimitExceededException($"No manager's limit meets or exceeds {amount} for employee {current.Id}");
	}
}