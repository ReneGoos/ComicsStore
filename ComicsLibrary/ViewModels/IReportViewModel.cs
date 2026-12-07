using ComicsLibrary.EditModels;
using ComicsLibrary.Helpers;
using System.Windows.Input;

namespace ComicsLibrary.ViewModels;

public interface IReportViewModel
{
    bool? Active { get; set; }
    string ItemFilter { get; set; }
    string ItemSort { get; set; }
    PagingCollectionView<ReportEditModel> PagingCollection { get; }
    ICommand StoreReportWindowCommand { get; }
}