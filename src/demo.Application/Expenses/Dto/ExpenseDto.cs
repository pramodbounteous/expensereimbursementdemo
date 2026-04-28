using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Expenses.Dto
{
    public class ExpenseDto
    {
        public long Id { get; set; }
        public string UserName { get; set; }

        public long UserId { get; set; }

        public string Title { get; set; }

        public string ExpenseType { get; set; }

        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; }

        public int Status { get; set; }

        public string ManagerComment { get; set; }
    }
}
