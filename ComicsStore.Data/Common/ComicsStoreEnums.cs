using ComicsLibrary.Core;
using System.ComponentModel;

namespace ComicsStore.Data.Common;

public enum Active
{
    active = 0,
    deleted = 1
}

public enum BookType
{
    book = 0,
    collection = 1,
    periodical = 2,
    secundary = 3
}

public enum YesNoInd
{
    yes = 0,
    no = 1
}

public enum CoverType
{
    softcover = 0,
    hardcover = 1
}

public enum StoryType
{
    story = 0,
    one = 1,
    gag = 2,
    cartoon = 3,
    illustrations = 4,
    excerpt = 5,
    review = 6
}

public enum TableType
{
    artist = 0,
    book,
    character,
    code,
    publisher,
    series,
    story
}

[Flags]
public enum ArtistType
{
    artist = 1,
    writer = 2,
    penciller = 4,
    inker = 8,
    colorist = 16,
    [ShortName("mr")]
    master = 32,
    letterer = 64,
    translator = 128,
    [ShortName("gl")]
    graphicslayout = 256,
    [ShortName("ed")]
    editor = 512,
    [ShortName("cv")]
    cover = 1024
}