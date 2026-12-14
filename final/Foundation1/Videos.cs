using System.Collections.Generic;

public class Video
{
    private readonly List<Comment> _comments = new List<Comment>();

    public string Title { get; }
    public string Author { get; }
    public int LengthInSeconds { get; }
    public IReadOnlyList<Comment> Comments => _comments.AsReadOnly();

    public Video(string title, string author, int lengthInSeconds)
    {
        Title = title;
        Author = author;
        LengthInSeconds = lengthInSeconds;
    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public int GetCommentCount()
    {
        return _comments.Count;
    }
}