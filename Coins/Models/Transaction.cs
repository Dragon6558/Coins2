using Coins.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Transaction
{
    public enum TransactionType 
    {
        Expense = 1,
        Income = 2,
        Transfer = 3
    }
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("User_Id")]
    public Guid UserId { get; set; }

    [Column("From_Wallet_Id")]
    public Guid FromWalletId { get; set; }

    [Column("To_Wallet_Id")]
    public Guid? ToWalletId { get; set; }

    [Column("Category_Id")]
    public int? CategoryId { get; set; }

    [Column("Type_Transaction")]
    public int TypeTransactionId { get; set; }

    [Required]
    public decimal Amount { get; set; }
    public decimal? AmountReceived { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;

    [MaxLength(100)]
    public string? Description { get; set; }

    // Навигационные свойства
    [ForeignKey("FromWalletId")]
    public virtual Wallet? FromWallet { get; set; }

    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }

    // ДОБАВЬТЕ ЭТУ СТРОКУ:
    [ForeignKey("ToWalletId")]
    public virtual Wallet? ToWallet { get; set; }
}