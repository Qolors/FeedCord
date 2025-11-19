using FeedCord.Common;

namespace FeedCord.Services.Interfaces
{
    public interface IFeedManager
    {
        Task<List<Post>> CheckForNewPostsAsync();
        Task<List<Post>> CheckForLastPostsAsync(int maxPostCount, DateTime? onwardDate);
        Task InitializeUrlsAsync();
        IReadOnlyDictionary<string, FeedState> GetAllFeedData();
    }
}
