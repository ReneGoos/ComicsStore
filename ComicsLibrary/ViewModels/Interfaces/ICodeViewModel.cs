using ComicsLibrary.Core;
using ComicsLibrary.EditModels;
using ComicsStore.Data.Common;
using ComicsStore.MiddleWare.Models.Output;
using SoftGoosR.Common.Core;
using System.Windows.Input;

namespace ComicsLibrary.ViewModels.Interfaces;

public interface ICodeViewModel : IBasicTableViewModel<CodeEditModel, CodeOutputModel>,
                                    IObservableObject,
                                    INotifyItemChanged
{
    ICommand DeleteSeriesFromListCommand { get; }
    ICommand DeleteStoryFromListCommand { get; }

    void DeleteSeriesFromList(int? seriesId);
    void HandleSeries(int? seriesId, int? oldSeriesId);
    void HandleStory(int? storyId, int? oldStoryId);
    void ItemChange(TableType table, int? id, ActionType actionType);
}