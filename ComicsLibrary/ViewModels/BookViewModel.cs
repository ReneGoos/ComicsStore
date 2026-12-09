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
using System.Windows.Input;

namespace ComicsLibrary.ViewModels;

public class BookViewModel : BasicTableViewModel<IBooksService, BookInputModel, BookInputPatchModel, BookOutputModel, BasicSearch, BookEditModel>, IBookViewModel
{
    private readonly IArtistsService _artistsService;
    private readonly IPublishersService _publishersService;
    private readonly ISeriesService _seriesService;
    private readonly IStoriesService _storiesService;

    public ICommand DeleteArtistFromListCommand { get; protected set; }
    public ICommand DeletePublisherFromListCommand { get; protected set; }
    public ICommand DeleteSeriesFromListCommand { get; protected set; }
    public ICommand DeleteStoryFromListCommand { get; protected set; }

    public BookViewModel(IBooksService booksService,
        IArtistsService artistsService,
        IPublishersService publishersService,
        ISeriesService seriesService,
        IStoriesService storiesService,
        INavigationService navigationService,
        IMapper mapper,
        IBasicListViewModel<BookOutputModel> books) : base(booksService, navigationService, mapper, books)
    {
        DeleteArtistFromListCommand = new RelayCommand<int?>(new Action<int?>(DeleteArtistFromList));
        DeletePublisherFromListCommand = new RelayCommand<int?>(new Action<int?>(DeletePublisherFromList));
        DeleteSeriesFromListCommand = new RelayCommand<int?>(new Action<int?>(DeleteSeriesFromList));
        DeleteStoryFromListCommand = new RelayCommand<int?>(new Action<int?>(DeleteStoryFromList));
        _artistsService = artistsService;
        _publishersService = publishersService;
        _seriesService = seriesService;
        _storiesService = storiesService;
    }

    public async void HandleArtist(int? artistId, int? oldArtistId)
    {
        var artist = artistId.HasValue ? Mapper.Map<ArtistOnlyEditModel>(await _artistsService.GetAsync(artistId.Value)) : null;
        IsDirty |= Item.HandleArtist(oldArtistId, artist, ItemPropertyChanged);
    }

    private void DeleteArtistFromList(int? artistId)
    {
        IsDirty |= Item.HandleArtist(artistId, null);
    }

    public async void HandlePublisher(int? publisherId, int? oldPublisherId)
    {
        var publisher = publisherId.HasValue ? Mapper.Map<PublisherOnlyEditModel>(await _publishersService.GetAsync(publisherId.Value)) : null;
        IsDirty |= Item.HandlePublisher(oldPublisherId, publisher, ItemPropertyChanged);
    }

    private void DeletePublisherFromList(int? publisherId)
    {
        IsDirty |= Item.HandlePublisher(publisherId, null);
    }

    public async void HandleSeries(int? seriesId, int? oldSeriesId)
    {
        var series = seriesId.HasValue ? Mapper.Map<SeriesOnlyEditModel>(await _seriesService.GetAsync(seriesId.Value)) : null;
        IsDirty |= Item.HandleSeries(oldSeriesId, series, ItemPropertyChanged);
    }

    private void DeleteSeriesFromList(int? seriesId)
    {
        IsDirty |= Item.HandleSeries(seriesId, null);
    }

    public async void HandleStory(int? storyId, int? oldStoryId)
    {
        var story = storyId.HasValue ? Mapper.Map<StoryOnlyEditModel>(await _storiesService.GetAsync(storyId.Value)) : null;
        IsDirty |= Item.HandleStory(oldStoryId, story, ItemPropertyChanged);
    }

    private void DeleteStoryFromList(int? storyId)
    {
        IsDirty |= Item.HandleStory(storyId, null);
    }

    public override void ItemChange(TableType table, int? id, ActionType actionType)
    {
        switch (actionType)
        {
            case ActionType.deleteItem:
                switch (table)
                {
                    case TableType.publisher:
                        DeletePublisherFromList(id);
                        break;

                    case TableType.series:
                        DeleteSeriesFromList(id);
                        break;

                    case TableType.story:
                        DeleteStoryFromList(id);
                        break;
                }
                break;

            case ActionType.updateItem:
                switch (table)
                {
                    case TableType.publisher:
                        HandlePublisher(id, id);
                        break;

                    case TableType.series:
                        HandleSeries(id, id);
                        break;

                    case TableType.story:
                        HandleStory(id, id);
                        break;
                }
                break;
        }
    }
}