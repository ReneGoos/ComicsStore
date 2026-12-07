using ComicsLibrary.Core;
using ComicsLibrary.EditModels;
using ComicsStore.Data.Common;
using ComicsStore.MiddleWare.Models.Output;
using SoftGoosR.Common.Core;
using System.Windows.Input;

namespace ComicsLibrary.ViewModels.Interfaces;

public interface ISeriesViewModel : IBasicTableViewModel<SeriesEditModel, SeriesOutputModel>,
                                    IObservableObject,
                                    INotifyItemChanged
{
    ICommand DeleteBookFromListCommand { get; }

    void DeleteBookFromList(int? bookId);
    void DeleteCode(int? codeId);
    void HandleBook(int? bookId, int? oldBookId);
    void HandleCode(int? codeId, int? oldCodeId);
    void ItemChange(TableType table, int? id, ActionType actionType);
}