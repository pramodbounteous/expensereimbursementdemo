using demo.Configuration.Dto;
using System.Threading.Tasks;

namespace demo.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
}
