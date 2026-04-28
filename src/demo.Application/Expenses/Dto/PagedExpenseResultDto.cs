using Abp.Application.Services.Dto;

namespace demo.Expenses.Dto
{
    public class PagedExpenseResultDto : PagedResultDto<ExpenseDto>
    {
        public PagedExpenseResultDto(int totalCount, System.Collections.Generic.IReadOnlyList<ExpenseDto> items)
            : base(totalCount, items)
        {
        }
    }
}