using demo.Expenses.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;


namespace demo.Expenses
{
    public interface IExpenseAppService
    {
        Task<List<ExpenseDto>> GetMyExpenses();

        Task<List<ExpenseDto>> GetAllExpenses();
        Task<PagedExpenseResultDto> GetMyExpensesPaged(PagedExpenseRequestDto input);   //for user

        Task<PagedExpenseResultDto> GetAllExpensesPaged(PagedExpenseRequestDto input);  //for admin

        Task CreateOrUpdate(CreateUpdateExpenseDto input);

        Task Delete(long id);

        Task Approve(ApproveRejectExpenseDto input);

        Task Reject(ApproveRejectExpenseDto input);

        Task UpdateManagerComment(UpdateCommentDto input);
    }
}
