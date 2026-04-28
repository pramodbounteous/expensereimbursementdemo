using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Expenses
{
    public class Expense : FullAuditedEntity<long>
    {
        public long UserId { get; set; }

        public string Title { get; set; }

        public string ExpenseType { get; set; }

        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; }

        public ExpenseStatus Status { get; set; }

        public string ManagerComment { get; set; }
    }
}
