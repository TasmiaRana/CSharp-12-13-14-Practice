using System;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace C__Practice.C_12
{
	// 1. Traditional Way 

	//public interface ILoggerService
	//{
	//	void LogInfo(string message);
	//}

	//public interface IEmailSender
	//{
	//	void SendEmail(string recipient, string subject, string body);
	//}

	//// 1. Base Class
	//public class BaseNotificationService
	//{
	//	protected readonly ILoggerService Logger;

	//	public BaseNotificationService(ILoggerService logger)
	//	{
	//		Logger = logger ?? throw new ArgumentNullException(nameof(logger));
	//	}
	//}

	//// 2. Derived Service Class
	//public class UserAlertService : BaseNotificationService
	//{
	//	private readonly IEmailSender _emailSender;
	//	private readonly string _adminEmail;

	//	public UserAlertService(ILoggerService logger, IEmailSender emailSender, string adminEmail)
	//		: base(logger)
	//	{
	//		_emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
	//		_adminEmail = !string.IsNullOrWhiteSpace(adminEmail)
	//			? adminEmail
	//			: throw new ArgumentException("Admin email cannot be empty", nameof(adminEmail));
	//	}

	//	public void SendSecurityAlert(string userEmail, string alertDetails)
	//	{
	//		Logger.LogInfo($"Dispatching security alert to user: {userEmail}");

	//		_emailSender.SendEmail(userEmail, "Security Alert", alertDetails);
	//		_emailSender.SendEmail(_adminEmail, $"[AUDIT] Security Alert sent to {userEmail}", alertDetails);
	//	}
	//}

	// ***** Primary Constructor Way *****

	// ***** 1 ***** Refactor BaseNotificationService:

	//Convert BaseNotificationService to use a Primary Constructor.

	//Perform the null check validation for logger.

	// ***** 2 ***** Refactor UserAlertService:

	//Convert UserAlertService to use a Primary Constructor.

	//Correctly chain the base class primary constructor(: base(...)).

	//Enforce parameter validation (emailSender non-null, adminEmail non-empty).

	//Ensure SendSecurityAlert(...) uses the injected parameters/fields properly.

	// ***** Verify Mechanics:

	//Think about which parameters need explicit backing fields/properties vs. which parameters can be captured directly by the compiler.

	public interface ILoggerService
	{
		void LogInfo(string message);
	}

	public interface IEmailSender
	{
		void SendEmail(string recipient, string subject, string body);
	}

	// 1. Base Class with Primary Constructor & Null Check
	public class BaseNotificationService(ILoggerService logger)
	{
		protected readonly ILoggerService Logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}

	// 2. Derived Class with Primary Constructor, Base Chaining & Validation
	public class UserAlertService(
		ILoggerService logger,
		IEmailSender emailSender,
		string adminEmail)
		: BaseNotificationService(logger) // Chaining parameters to base primary constructor
	{

		//Execution Order: Field initializers run when the object is instantiated,
		// ensuring validation errors are thrown immediately before any methods can be invoked.
		private readonly IEmailSender _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
		private readonly string _adminEmail = !string.IsNullOrWhiteSpace(adminEmail)
				? adminEmail
				: throw new ArgumentException("Admin email cannot be empty", nameof(adminEmail));
		public void SendSecurityAlert(string userEmail, string alertDetails)
		{
			Logger.LogInfo($"Dispatching security alert to user: {userEmail}");

			_emailSender.SendEmail(userEmail, "Security Alert", alertDetails);
			_emailSender.SendEmail(_adminEmail, $"[AUDIT] Security Alert sent to {userEmail}", alertDetails);
		}
	}
}
