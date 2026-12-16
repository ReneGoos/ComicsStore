using AutoMapper;
using ComicsLibrary.Core;
using ComicsLibrary.EditModels;
using ComicsLibrary.ListViewModels;
using ComicsLibrary.Navigation;
using ComicsLibrary.ViewModels.Interfaces;
using ComicsStore.Data.Common;
using ComicsStore.Data.Model.Search;
using ComicsStore.MiddleWare.Models.Input;
using ComicsStore.MiddleWare.Models.Output;
using ComicsStore.MiddleWare.Services.Interfaces;
using SoftGoosR.Windows.Core;
using System.ComponentModel;
using System.Windows.Input;

namespace ComicsLibrary.ViewModels;

public class StoryViewModel : BasicTableViewModel<IStoriesService,
                                                  StoryInputModel,
                                                  StoryInputPatchModel,
                                                  StoryOutputModel,
                                                  StorySearch,
                                                  StoryEditModel>, IStoryViewModel, IOriginStoryViewModel
{
    public ICommand DeleteArtistFromListCommand { get; protected set; }
    public ICommand DeleteBookFromListCommand { get; protected set; }
    public ICommand DeleteCharacterFromListCommand { get; protected set; }
    public ICommand DeleteOriginFromListCommand { get; protected set; }

    private readonly IArtistsService _artistsService;
    private readonly IBooksService _booksService;
    private readonly ICharactersService _charactersService;
    private readonly ICodesService _codesService;
    private readonly StoryListViewModel _stories;
    private ICollection<StoryArtistEditModel> _pinnedArtists = [];
    private ICollection<int> _pinnedBooks = [];
    private ICollection<int> _pinnedCharacters = [];
    private int? _pinnedCodeId = null;
    private string _pinnedStoryType;
    private string _pinnedLanguage;

    private void StoryViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "Item")
        {
            _stories.LoadOriginStories();
            RaisePropertyChanged("OriginStories");
        }
    }

    public IEnumerable<StoryOutputModel> OriginStories => _stories.OriginStories;

    public StoryViewModel(IStoriesService storiesService,
        IArtistsService artistsService,
        IBooksService booksService,
        ICharactersService charactersService,
        ICodesService codesService,
        INavigationService navigationService,
        IMapper mapper,
        IBasicListViewModel<StoryOutputModel> stories) : base(storiesService, navigationService, mapper, stories)
    {
        DeleteArtistFromListCommand = new RelayCommand<int?>(new Action<int?>(DeleteArtistFromList));
        DeleteBookFromListCommand = new RelayCommand<int?>(new Action<int?>(DeleteBookFromList));
        DeleteCharacterFromListCommand = new RelayCommand<int?>(new Action<int?>(DeleteCharacterFromList));
        DeleteOriginFromListCommand = new RelayCommand<int?>(new Action<int?>(DeleteOriginFromList));

        PropertyChanged += StoryViewModel_PropertyChanged;
        _artistsService = artistsService;
        _booksService = booksService;
        _charactersService = charactersService;
        _codesService = codesService;
        _stories = stories as StoryListViewModel;
    }

    public async void HandleArtist(int? artistId, int? oldArtistId)
    {
        var artist = artistId.HasValue ? Mapper.Map<ArtistOnlyEditModel>(await _artistsService.GetAsync(artistId.Value)) : null;
        IsDirty |= Item.HandleArtist(oldArtistId, artist, ItemPropertyChanged);
    }

    public void DeleteArtistFromList(int? artistId)
    {
        IsDirty |= Item.HandleArtist(artistId, null);
    }

    public async void HandleBook(int? bookId, int? oldBookId)
    {
        var book = bookId.HasValue ? Mapper.Map<BookOnlyEditModel>(await _booksService.GetAsync(bookId.Value)) : null;
        IsDirty |= Item.HandleBook(oldBookId, book, ItemPropertyChanged);
    }

    public void DeleteBookFromList(int? bookId)
    {
        IsDirty |= Item.HandleBook(bookId, null);
    }

    public async void HandleCharacter(int? characterId, int? oldCharacterId)
    {
        var character = characterId.HasValue ? Mapper.Map<CharacterOnlyEditModel>(await _charactersService.GetAsync(characterId.Value)) : null;
        IsDirty |= Item.HandleCharacter(oldCharacterId, character, ItemPropertyChanged);
    }

    public void DeleteCharacterFromList(int? characterId)
    {
        IsDirty |= Item.HandleCharacter(characterId, null);
    }

    public async void HandleCode(int? codeId, int? oldCodeId)
    {
        var code = codeId.HasValue ? Mapper.Map<CodeOnlyEditModel>(await _codesService.GetAsync(codeId.Value)) : null;
        IsDirty |= Item.HandleCode(oldCodeId, code);
    }

    public void DeleteCode(int? codeId)
    {
        IsDirty |= Item.HandleCode(codeId, null);
    }

    public async void HandleOriginStory(int? originStoryId, int? oldOriginStoryId)
    {
        if (originStoryId != oldOriginStoryId)
        {
            _stories.LoadOriginStories();
            RaisePropertyChanged("OriginStories");
        }
        var story = originStoryId.HasValue ? Mapper.Map<StoryOnlyEditModel>(await _itemService.GetAsync(originStoryId.Value)) : null;
        IsDirty |= Item.HandleOriginStory(oldOriginStoryId, story);
    }

    public void DeleteOriginStory(int? originStoryId)
    {
        IsDirty |= Item.HandleOriginStory(originStoryId, null);
    }

    public async void HandleStoryOrigin(int? originStoryId, int? oldOriginStoryId)
    {
        var originStory = originStoryId.HasValue ? Mapper.Map<StoryOnlyEditModel>(await _itemService.GetAsync(originStoryId.Value)) : null;
        IsDirty |= Item.HandleStoryOrigin(oldOriginStoryId, originStory, ItemPropertyChanged);
    }

    public void DeleteOriginFromList(int? originStoryId)
    {
        IsDirty |= Item.HandleStoryOrigin(originStoryId, null);
    }

    protected override void SetPinnedLinks()
    {
        base.SetPinnedLinks();

        _pinnedArtists = [.. Item.StoryArtist.Select(sa => new StoryArtistEditModel { ArtistId = sa.ArtistId, ArtistType = sa.ArtistType })];
        _pinnedBooks = [.. Item.StoryBook.Select(sb => sb.BookId.Value)];
        _pinnedCharacters = [.. Item.StoryCharacter.Select(sc => sc.CharacterId.Value)];

        _pinnedCodeId = Item.CodeId;
        _pinnedStoryType = Item.StoryType;
        _pinnedLanguage = Item.Language;
    }

    protected override void AddPinnedLinks()
    {
        base.AddPinnedLinks();

        foreach (var pinnedArtist in _pinnedArtists)
        {
            HandleArtist(pinnedArtist.ArtistId, null);
            foreach (var storyArtist in Item.StoryArtist)
            {
                if (storyArtist.ArtistId == pinnedArtist.ArtistId)
                {
                    storyArtist.ArtistType = pinnedArtist.ArtistType;
                }
            }
        }

        foreach (var pinnedBook in _pinnedBooks)
        {
            HandleBook(pinnedBook, null);
        }

        foreach (var pinnedCharacter in _pinnedCharacters)
        {
            HandleCharacter(pinnedCharacter, null);
        }

        if (_pinnedCodeId.HasValue)
        {
            HandleCode(_pinnedCodeId, null);
        }

        Item.StoryType = _pinnedStoryType;
        Item.Language = _pinnedLanguage;
    }

    protected override async void SaveAsync()
    {
        base.SaveAsync();
    }

    public override async void ItemChange(TableType table, int? id, ActionType actionType)
    {
        switch (actionType)
        {
            case ActionType.deleteItem:
                switch (table)
                {
                    case TableType.artist:
                        DeleteArtistFromList(id);
                        break;

                    case TableType.book:
                        DeleteBookFromList(id);
                        break;

                    case TableType.character:
                        DeleteCharacterFromList(id);
                        break;

                    case TableType.code:
                        DeleteCode(id);
                        break;

                    case TableType.story:
                        DeleteOriginStory(id);
                        DeleteOriginFromList(id);
                        UpdateItemsList(new StoryOutputModel { Id = id.Value }, true);
                        break;
                }
                break;

            case ActionType.updateItem:
                switch (table)
                {
                    case TableType.artist:
                        HandleArtist(id, id);
                        break;

                    case TableType.book:
                        HandleBook(id, id);
                        break;

                    case TableType.character:
                        HandleCharacter(id, id);
                        break;

                    case TableType.code:
                        HandleCode(id, id);
                        break;

                    case TableType.story:
                        HandleOriginStory(id, id);
                        HandleStoryOrigin(id, id);

                        var originStory = id.HasValue ? Mapper.Map<StoryOutputModel>(await _itemService.GetAsync(id.Value)) : null;
                        UpdateItemsList(originStory);
                        break;
                }
                break;
        }
    }
}
