using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Expenses.Dto
{
    public class GetExpenseInput
    {
        public string Search { get; set; }

        public string ExpenseType { get; set; }

        public int? Status { get; set; }
    }
}
