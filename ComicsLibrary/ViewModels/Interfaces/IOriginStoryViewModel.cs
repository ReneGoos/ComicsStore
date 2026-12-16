using ComicsLibrary.Core;
using ComicsLibrary.EditModels;
using ComicsLibrary.ViewModels.Interfaces;
using ComicsStore.Data.Common;
using ComicsStore.MiddleWare.Models.Output;
using SoftGoosR.Common.Core;
using System.Windows.Input;

namespace ComicsLibrary.ViewModels;

public interface IOriginStoryViewModel : IBasicTableViewModel<StoryEditModel, StoryOutputModel>,
                                    IObservableObject,
                                    INotifyItemChanged
{
    ICommand DeleteArtistFromListCommand { get; }
    ICommand DeleteBookFromListCommand { get; }
    ICommand DeleteCharacterFromListCommand { get; }
    ICommand DeleteOriginFromListCommand { get; }
    IEnumerable<StoryOutputModel> OriginStories { get; }

    void DeleteArtistFromList(int? artistId);
    void DeleteBookFromList(int? bookId);
    void DeleteCharacterFromList(int? characterId);
    void DeleteCode(int? codeId);
    void DeleteOriginFromList(int? originStoryId);
    void DeleteOriginStory(int? originStoryId);
    void HandleArtist(int? artistId, int? oldArtistId);
    void HandleBook(int? bookId, int? oldBookId);
    void HandleCharacter(int? characterId, int? oldCharacterId);
    void HandleCode(int? codeId, int? oldCodeId);
    //void HandleOriginStory(int? originStoryId, int? oldOriginStoryId);
    //void HandleStoryOrigin(int? originStoryId, int? oldOriginStoryId);
    void ItemChange(TableType table, int? id, ActionType actionType);
}