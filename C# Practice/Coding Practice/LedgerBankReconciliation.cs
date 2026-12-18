
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

//3.The Batch Transaction Reconciliation Service
//	• The Business Context: A nightly batch job processes payments from multiple regional banks and reconciles them against
//	internal ledger balances.
//	• Core Requirements:
//		○ Accept two collections: List<BankTransaction> and List<InternalLedgerEntry>.
//		○ Group entries by transaction ID and flag discrepancies
//			(e.g., missing records on either side, mismatched amounts, or status mismatches).
//		○ Produce a ReconciliationReport object summarizing total matched, mismatched, and missing amounts.
//	• What They Evaluate: LINQ join/grouping operations, efficient lookup maps (Dictionary<string, T>), and defensive 
//			programming against null or missing data. 
// Whenever you'd like to tackle any of these (or finish writing the async API pagination method from earlier), 
// let me know which one you want to write in C# first!


public class BankTransaction
{
	public int Id { get; set; }
	public DateTime Date { get; set; }
	public decimal Amount { get; set; }
	public string Status { get; set; }
	public int FromCustomerId { get; set; }
	public int ToCustomerId { get; set; }
}

public class InternalLedgerEntry
{
	public int Id { get; set; }
	public int? BankTransactionId { get; set; }
	public decimal Amount { get; set; }
	public DateTime Date { get; set; }
	public string Status { get; set; }
	public int FromCustomerId { get; set; }
	public int ToCustomerId { get; set; }

}

public class TransactionDiscrepancy
{
	public BankTransaction BankTransaction { get; set; }
	public InternalLedgerEntry LedgerEntry { get; set; }
	public string DiscrepancyReason { get; set; } // e.g., "Amount mismatch", "Status mismatch"
}

public class ReconciliationReport
{
	public int MatchedCount { get; set; }
	public decimal TotalMatchedAmount { get; set; }

	public int MismatchedCount { get; set; }
	public List<TransactionDiscrepancy> Mismatches { get; set; } = new();

	public List<BankTransaction> MissingInLedger { get; set; } = new();
	public List<InternalLedgerEntry> MissingInBank { get; set; } = new();

	public static ReconciliationReport GenerateReconciliationReport(List<BankTransaction> bankTransactions,
																List<InternalLedgerEntry> internalLedgerEntries)
	{
		ReconciliationReport _reconciliationReport = new ReconciliationReport();

		//Missing in bank ledgers
		HashSet<int> bankIds = bankTransactions.Select(x => x.Id).ToHashSet();
		_reconciliationReport.MissingInBank = internalLedgerEntries
															.FindAll(x => !x.BankTransactionId.HasValue
																		|| !bankIds.Contains(x.BankTransactionId.Value)).ToList();

		//Missing in ledger bank transactions
		HashSet<int> bankIdsInLedger = internalLedgerEntries
												.Where(x => x.BankTransactionId != null)
												.Select(x => x.BankTransactionId.Value)
												.ToHashSet();
		_reconciliationReport.MissingInLedger = bankTransactions
															.FindAll(x => !bankIdsInLedger.Contains(x.Id)).ToList();

		// Matched entries count where status and amount are same in both collections
		_reconciliationReport.MatchedCount = 0;

		//Option A: Keep only the first occurrence if duplicate bankIds appear in ledger
		//Dictionary<int, InternalLedgerEntry> internalLedgerDict = internalLedgerEntries
		//	.Where(x => x.BankTransactionId != null)
		//	.DistinctBy(x => x.BankTransactionId.Value)
		//	.ToDictionary(
		//		x => x.BankTransactionId.Value,
		//		x => x
		//	);

		Dictionary<int, InternalLedgerEntry> internalLedgerDict = internalLedgerEntries
														.Where(x => x.BankTransactionId != null)
														.ToDictionary(
																x => x.BankTransactionId.Value,
																x => x
															);

		// Entries where status or amount is not same in both collections
		_reconciliationReport.Mismatches = new List<TransactionDiscrepancy>();

		// Matched entries in both collections and sum of total amount in these entries
		_reconciliationReport.TotalMatchedAmount = 0;


		foreach (var bankTransact in bankTransactions)
		{
			if (internalLedgerDict.TryGetValue(bankTransact.Id, out var ledgerEntry))
			{
				bool isAmountSame = ledgerEntry.Amount == bankTransact.Amount;
				bool isStatusSame = string.Equals(ledgerEntry.Status, bankTransact.Status, StringComparison.OrdinalIgnoreCase);
				if (isAmountSame && isStatusSame)
				{
					_reconciliationReport.TotalMatchedAmount += bankTransact.Amount;
					_reconciliationReport.MatchedCount++;
				}
				else
				{
					var discrepancy = new TransactionDiscrepancy
					{
						BankTransaction = bankTransact,
						LedgerEntry = ledgerEntry,
						DiscrepancyReason = !isAmountSame && !isStatusSame
											? "Amount and Status Mismatched"
											: !isAmountSame ? "Amount Mismatched" : "Status Mismatched"
					};
					_reconciliationReport.Mismatches.Add(discrepancy);
				}
			}
		}

		_reconciliationReport.MismatchedCount = _reconciliationReport.Mismatches.Count;

		return _reconciliationReport;
	}
}