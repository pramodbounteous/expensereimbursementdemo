using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo.Expenses.Dto
{
    public class ApproveRejectExpenseDto
    {
        public long Id { get; set; }

        public string ManagerComment { get; set; }

        public decimal? AdjustedAmount { get; set; }
    }
}
