using ComicsLibrary.Core;
using ComicsLibrary.EditModels;
using ComicsStore.Data.Common;
using ComicsStore.MiddleWare.Models.Output;
using SoftGoosR.Common.Core;
using System.Windows.Input;

namespace ComicsLibrary.ViewModels.Interfaces;

public interface IPublisherViewModel : IBasicTableViewModel<PublisherEditModel, PublisherOutputModel>,
                                    IObservableObject,
                                    INotifyItemChanged
{
    ICommand DeleteBookFromListCommand { get; }

    void DeleteBookFromList(int? bookId);
    void HandleBook(int? bookId, int? oldBookId);
    void ItemChange(TableType table, int? id, ActionType actionType);
}