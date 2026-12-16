using ComicsLibrary.Core;
using ComicsLibrary.EditModels;
using ComicsStore.Data.Common;
using ComicsStore.MiddleWare.Models.Output;
using SoftGoosR.Common.Core;
using System.Windows.Input;

namespace ComicsLibrary.ViewModels.Interfaces;

public interface IArtistViewModel : IBasicTableViewModel<ArtistEditModel, ArtistOutputModel>,
                                    IObservableObject, 
                                    INotifyItemChanged
{
//    ICommand DeleteBookFromListCommand { get; }
    ICommand DeleteMainArtistFromListCommand { get; }
    ICommand DeletePseudonymArtistFromListCommand { get; }
//    ICommand DeleteStoryFromListCommand { get; }

    void HandleBook(int? bookId, int? oldBookId);
    void HandleMainArtist(int? mainArtistId, int? oldMainArtistId);
    void HandlePseudonymArtist(int? pseudonymArtistId, int? oldPseudonymArtistId);
    void HandleStory(int? storyId, int? oldStoryId);
    void ItemChange(TableType table, int? id, ActionType actionType);
}