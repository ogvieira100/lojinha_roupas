using CommunityToolkit.Mvvm.Input;
using System.Mobiles.Models;

namespace System.Mobiles.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}