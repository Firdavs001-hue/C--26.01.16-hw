using Domain.Models;

namespace Infrastructure.Service;

public class PostService
{
    List<Post> posts = new List<Post>();

    public List<Post> GetPosts()
    {
        return posts;
    }
    public void AddPost(Post post)
    {
        posts.Add(post);
    }

    public void UpdatePost(Post post)
    {
        var existing = posts.Find(p=>p.Id==post.Id);
        if(existing != null)
        {
            existing.Title = post.Title;
            existing.Description = post.Description;
            existing.CreatedAt = post.CreatedAt;
            existing.voteAmount = post.voteAmount;
        }
    }

    public void DeletePost(int id)
    {
        var post = posts.Find(p=>p.Id==id);
        if(post != null)
        {
            posts.Remove(post);
        }
    }
}
