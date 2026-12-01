using System;
using System.Collections.Generic;

namespace NexaPay.Web.Models;

public partial class Wallet
{
    public int WalletId { get; set; }

    public int CustomerId { get; set; }

    public decimal? Balance { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual ICollection<AddMoney> AddMoneys { get; set; } = new List<AddMoney>();

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<Transaction> TransactionReceiverWallets { get; set; } = new List<Transaction>();

    public virtual ICollection<Transaction> TransactionSenderWallets { get; set; } = new List<Transaction>();
}
