using Abp.Application.Services.Dto;

namespace demo.Expenses.Dto
{
    public class PagedExpenseRequestDto : PagedResultRequestDto
    {
        public string Search { get; set; }

        public string ExpenseType { get; set; }

        public int? Status { get; set; }
    }
}