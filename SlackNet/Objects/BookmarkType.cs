namespace SlackNet;

public enum BookmarkType
{
    Link,

    /// <summary>
    /// A folder of bookmarks, listed by <see cref="WebApi.IBookmarksApi.List"/> when it's called with <c>includeFolders</c> set to <c>true</c>.
    /// </summary>
    LocalFolder
}