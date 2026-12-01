using System;
using System.Collections.Generic;

namespace NexaPay.Web.Models;

public partial class AddMoney
{
    public int AddMoneyId { get; set; }

    public int WalletId { get; set; }

    public decimal Amount { get; set; }

    public string? PaymentMethod { get; set; }

    public DateTime? AddedDate { get; set; }

    public virtual Wallet Wallet { get; set; } = null!;
}
