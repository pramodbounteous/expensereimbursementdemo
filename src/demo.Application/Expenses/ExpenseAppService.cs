using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using Abp.UI;
using demo.Authorization;
using demo.Authorization.Users;
using demo.Expenses.Dto;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace demo.Expenses
{
    public class ExpenseAppService : ApplicationService, IExpenseAppService
    {
        private readonly IRepository<Expense, long> _expenseRepository;
        private readonly IRepository<User, long> _userRepository;

        public ExpenseAppService(
     IRepository<Expense, long> expenseRepository,
     IRepository<User, long> userRepository)
        {
            _expenseRepository = expenseRepository;
            _userRepository = userRepository;
        }

        public async Task<List<ExpenseDto>> GetMyExpenses()
        {
            var userId = AbpSession.GetUserId();

            var data = _expenseRepository.GetAll()
                .Where(x => x.UserId == userId)
                .Select(x => new ExpenseDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    Title = x.Title,
                    ExpenseType = x.ExpenseType,
                    Amount = x.Amount,
                    ExpenseDate = x.ExpenseDate,
                    Status = (int)x.Status,
                    ManagerComment = x.ManagerComment
                }).ToList();

            return data;
        }

        public async Task<List<ExpenseDto>> GetAllExpenses()
        {
            var data = _expenseRepository.GetAll()
                .Select(x => new ExpenseDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    UserName = _userRepository.GetAll()
    .Where(u => u.Id == x.UserId)
    .Select(u => u.UserName)
    .FirstOrDefault(),
                    Title = x.Title,
                    ExpenseType = x.ExpenseType,
                    Amount = x.Amount,
                    ExpenseDate = x.ExpenseDate,
                    Status = (int)x.Status,
                    ManagerComment = x.ManagerComment
                }).ToList();

            return data;
        }

        public async Task CreateOrUpdate(CreateUpdateExpenseDto input)
        {
            if (string.IsNullOrWhiteSpace(input.Title))
            {
                throw new UserFriendlyException("Title is required.");
            }

            if (input.Amount <= 0)
            {
                throw new UserFriendlyException("Amount must be greater than zero.");
            }

            if (input.ExpenseDate == default)
            {
                throw new UserFriendlyException("Expense date is required.");
            }

            if (input.Id == null)
            {
                await _expenseRepository.InsertAsync(new Expense
                {
                    UserId = AbpSession.GetUserId(),
                    Title = input.Title,
                    ExpenseType = input.ExpenseType,
                    Amount = input.Amount,
                    ExpenseDate = input.ExpenseDate,
                    Status = ExpenseStatus.Pending
                });
            }
            else
            {
                var entity = await _expenseRepository.GetAsync(input.Id.Value);

                entity.Title = input.Title;
                entity.ExpenseType = input.ExpenseType;
                entity.Amount = input.Amount;
                entity.ExpenseDate = input.ExpenseDate;
            }
        }

        public async Task Delete(long id)
        {
            var entity = await _expenseRepository.GetAsync(id);

            var currentUserId = AbpSession.GetUserId();

            bool isAdmin = await PermissionChecker.IsGrantedAsync(PermissionNames.Pages_Users);

            if (isAdmin)
            {
                if (entity.Status != ExpenseStatus.Rejected)
                {
                    throw new UserFriendlyException("Admin can delete only rejected expenses.");
                }
            }
            else
            {
                if (entity.UserId != currentUserId)
                {
                    throw new UserFriendlyException("You can delete only your own expenses.");
                }

                if (entity.Status != ExpenseStatus.Pending)
                {
                    throw new UserFriendlyException("You can delete only pending expenses.");
                }
            }

            await _expenseRepository.DeleteAsync(entity);
        }

        public async Task Approve(ApproveRejectExpenseDto input)
        {
            var entity = await _expenseRepository.GetAsync(input.Id);

            entity.Status = ExpenseStatus.Approved;
            entity.ManagerComment = input.ManagerComment;

            if (input.AdjustedAmount.HasValue)
                entity.Amount = input.AdjustedAmount.Value;
        }

        public async Task Reject(ApproveRejectExpenseDto input)
        {
            var entity = await _expenseRepository.GetAsync(input.Id);

            entity.Status = ExpenseStatus.Rejected;
            entity.ManagerComment = input.ManagerComment;
        }

        //for user filtering and paging

        public async Task<PagedExpenseResultDto> GetMyExpensesPaged(PagedExpenseRequestDto input)
        {
            var userId = AbpSession.GetUserId();

            var query = _expenseRepository.GetAll()
                .Where(x => x.UserId == userId);

            if (!string.IsNullOrWhiteSpace(input.Search))
            {
                query = query.Where(x => x.Title.Contains(input.Search));
            }

            if (!string.IsNullOrWhiteSpace(input.ExpenseType))
            {
                query = query.Where(x => x.ExpenseType == input.ExpenseType);
            }

            if (input.Status.HasValue)
            {
                query = query.Where(x => (int)x.Status == input.Status.Value);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.Id)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .Select(x => new ExpenseDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    Title = x.Title,
                    ExpenseType = x.ExpenseType,
                    Amount = x.Amount,
                    ExpenseDate = x.ExpenseDate,
                    Status = (int)x.Status,
                    ManagerComment = x.ManagerComment
                })
                .ToListAsync();

            return new PagedExpenseResultDto(totalCount, items);
        }


        //for admin filtering and paging
        public async Task<PagedExpenseResultDto> GetAllExpensesPaged(PagedExpenseRequestDto input)
        {
            var query = _expenseRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(input.Search))
            {
                query = query.Where(x => x.Title.Contains(input.Search));
            }

            if (!string.IsNullOrWhiteSpace(input.ExpenseType))
            {
                query = query.Where(x => x.ExpenseType == input.ExpenseType);
            }

            if (input.Status.HasValue)
            {
                query = query.Where(x => (int)x.Status == input.Status.Value);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.Id)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .Select(x => new ExpenseDto
                {
                    Id = x.Id,
                    UserId = x.UserId,
                    UserName = _userRepository.GetAll()
    .Where(u => u.Id == x.UserId)
    .Select(u => u.UserName)
    .FirstOrDefault(),
                    Title = x.Title,
                    ExpenseType = x.ExpenseType,
                    Amount = x.Amount,
                    ExpenseDate = x.ExpenseDate,
                    Status = (int)x.Status,
                    ManagerComment = x.ManagerComment
                })
                .ToListAsync();

            return new PagedExpenseResultDto(totalCount, items);
        }

        public async Task UpdateManagerComment(UpdateCommentDto input)
        {
            var entity = await _expenseRepository.GetAsync(input.Id);

            entity.ManagerComment = input.ManagerComment;
        }
    }
}