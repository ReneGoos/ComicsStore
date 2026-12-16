using ComicsLibrary.Core;
using ComicsLibrary.EditModels;
using ComicsStore.Data.Common;
using ComicsStore.MiddleWare.Models.Output;
using SoftGoosR.Common.Core;
using System.Windows.Input;

namespace ComicsLibrary.ViewModels.Interfaces;

public interface IBookViewModel : IBasicTableViewModel<BookEditModel, BookOutputModel>,
                                    IObservableObject,
                                    INotifyItemChanged
{
    ICommand DeleteArtistFromListCommand { get; }
    ICommand DeletePublisherFromListCommand { get; }
    ICommand DeleteSeriesFromListCommand { get; }
    ICommand DeleteStoryFromListCommand { get; }

    void HandleArtist(int? artistId, int? oldArtistId);
    void HandlePublisher(int? publisherId, int? oldPublisherId);
    void HandleSeries(int? seriesId, int? oldSeriesId);
    void HandleStory(int? storyId, int? oldStoryId);
    void ItemChange(TableType table, int? id, ActionType actionType);
}