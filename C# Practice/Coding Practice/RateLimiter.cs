using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Timers;

//Welcome to the whiteboard! Let's tackle this sliding-window rate limiter together in C#.

//Here is the contract and context for our implementation:

//**Requirements & Rules:**

//***Limits:**Allow a maximum of * *5 requests per 10-second window** per client ID.
//* **Sliding Window:**Time is continuous.A request at `12:00:09` must count against a request made at 
//`12:00:00`, but once the clock hits `12:00:10`, that `12:00:00` request falls out of the 10-second window.
//* **State Management:**You'll need to store request history per `clientId` and
//clean out expired timestamps on the fly.

//How do you want to structure your class, and what data structure are you thinking 
//of using to track the timestamps for each client?

//Whenever you're ready, draft your class skeleton and we can walk through your implementation together!


namespace C__Practice
{
	public interface IRateLimiter
	{
		bool AllowRequest(string clientId);
	}

	public class RateLimiter : IRateLimiter
	{
		private readonly Dictionary<String, Queue<DateTime>> requests = new Dictionary<String, Queue<DateTime>>();
		private const int MAX_REQUESTS = 5;

		public void cleanupOldRequests(String clientId, DateTime currentRequestTime)
		{
			//here currentRequestTime is passed because we want to make sure exact time across complete method	
			Queue<DateTime> clientQueue = requests[clientId];
			while (clientQueue.Count > 0 && currentRequestTime > clientQueue.Peek().AddSeconds(10))
			{
				clientQueue.Dequeue();
			}

		}

		// Max 5 requests per 10-second window per client ID
		public bool AllowRequest(string clientId)
		{
			DateTime currentRequestTime = DateTime.UtcNow;

			// ClientID spotted only the first time
			if (!requests.ContainsKey(clientId))
				requests[clientId] = new Queue<DateTime>();

			// clean all expired timestamps against the client
			cleanupOldRequests(clientId, currentRequestTime);
			Queue<DateTime> clientQueue = requests[clientId];
			if (clientQueue.Count >= MAX_REQUESTS)
				return false;
			clientQueue.Enqueue(currentRequestTime);
			return true;
		}
	}


}
