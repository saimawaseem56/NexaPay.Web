using System;
using System.Collections.Generic;

namespace NexaPay.Web.Models;

public partial class Transaction
{
    public int TransactionId { get; set; }

    public int SenderWalletId { get; set; }

    public int ReceiverWalletId { get; set; }

    public decimal Amount { get; set; }

    public string? TransactionType { get; set; }

    public DateTime? TransactionDate { get; set; }

    public string? Status { get; set; }

    public virtual Wallet ReceiverWallet { get; set; } = null!;

    public virtual Wallet SenderWallet { get; set; } = null!;
}
