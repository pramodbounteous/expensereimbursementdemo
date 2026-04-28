using Abp.Application.Services;
using demo.Sessions.Dto;
using System.Threading.Tasks;

namespace demo.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}
