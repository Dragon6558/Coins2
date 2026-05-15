using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;

namespace Coins.Models
{
    public class TransactionDisplayItem
    {
        public Guid Id { get; set; }
        public string Title { get; set; } 
        public string Date { get; set; } 
        public string Amount { get; set; }   
        public Brush AmountBrush { get; set; }
        public string Description { get; set; }
        public int TypeId { get; set; }
    }
}
