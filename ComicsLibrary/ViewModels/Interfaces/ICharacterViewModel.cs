using ComicsLibrary.Core;
using ComicsLibrary.EditModels;
using ComicsStore.Data.Common;
using ComicsStore.MiddleWare.Models.Output;
using SoftGoosR.Common.Core;
using System.Windows.Input;

namespace ComicsLibrary.ViewModels.Interfaces;

public interface ICharacterViewModel : IBasicTableViewModel<CharacterEditModel, CharacterOutputModel>,
                                    IObservableObject,
                                    INotifyItemChanged
{
    ICommand DeleteStoryFromListCommand { get; }

    void HandleStory(int? storyId, int? oldStoryId);
    void ItemChange(TableType table, int? id, ActionType actionType);
}