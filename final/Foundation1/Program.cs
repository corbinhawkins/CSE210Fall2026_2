using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        Video steering = new Video("Steering a Model Car", "Workshop Notes", 265);
        steering.AddComment(new Comment("Alex", "I can see the linkage move at 1:20."));
        steering.AddComment(new Comment("Tia", "Which servo did you use?"));
        steering.AddComment(new Comment("Ben", "Centering the wheels first helped."));

        Video printing = new Video("Printing a Set of Wheels", "Layer by Layer", 342);
        printing.AddComment(new Comment("Maya", "The tread comparison was helpful."));
        printing.AddComment(new Comment("Lee", "How long did each wheel take?"));
        printing.AddComment(new Comment("Sam", "I tried the wider wheel on mine."));
        printing.AddComment(new Comment("Zoe", "I'd like to see a gravel test."));

        Video display = new Video("Adding a Dashboard Display", "Circuit Desk", 198);
        display.AddComment(new Comment("Ari", "The larger digits are easier to read."));
        display.AddComment(new Comment("Kim", "Could it show battery level too?"));
        display.AddComment(new Comment("Max", "The wiring diagram helped me finish."));

        List<Video> videos = new List<Video> { steering, printing, display };

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.Title}");
            Console.WriteLine($"Author: {video.Author}");
            Console.WriteLine($"Length: {video.LengthInSeconds} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");

            foreach (Comment comment in video.Comments)
            {
                Console.WriteLine($"  {comment.Name}: {comment.Text}");
            }

            Console.WriteLine();
        }
    }
}