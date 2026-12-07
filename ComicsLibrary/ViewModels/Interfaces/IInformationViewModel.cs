using ComicsLibrary.EditModels;
using ComicsLibrary.Helpers;
using ComicsStore.Data.Model.Search;
using System.Windows.Input;

namespace ComicsLibrary.ViewModels.Interfaces;

public interface IInformationViewModel
{
    bool? Active { get; set; }
    ICommand GetCommand { get; }
    StoryEditModel Item { get; }
    string ItemFilter { get; set; }
    string ItemSort { get; set; }
    PagingCollectionView<InformationEditModel> PagingCollection { get; }
    IdSearch Search { get; set; }
    ICommand StoreInformationWindowCommand { get; }
}