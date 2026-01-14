using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VTS_Task.Models
{
    public class SaleInvoice
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }

        public DateTime Date { get; set; }

        public decimal TotalDiscount { get; set; }
        public decimal TotalAmount { get; set; }

        public virtual ICollection<SaleInvoiceItem> Items { get; set; }
    }

  

}