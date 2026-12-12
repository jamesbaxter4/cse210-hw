using System;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices.Marshalling;
using System.Threading.Tasks.Dataflow;
using System.Transactions;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("Snowmobiling in Island Park", "Muskoka Freerider", 600);
        Video video2 = new Video("New Car Compound", "AdamLZ", 720);
        Video video3 = new Video("Replacing the Timing Belt on 2002 Tundra", "CarMechanic", 480);

        video1.AddComment(new Comment("Jon", "Such rad place!"));
        video1.AddComment(new Comment("James", "Those boeties could use some work."));
        video1.AddComment(new Comment("JJ", "That snowmobile sounds so good!"));

        video2.AddComment(new Comment("Mike", "Do you have enough cars?"));
        video2.AddComment(new Comment("Jameson", "Wow that R32 is insane."));
        video2.AddComment(new Comment("Andres", "Nissans are overrated."));

        video3.AddComment(new Comment("Bo", "My truck blew up after this video..."));
        video3.AddComment(new Comment("Tyler", "You made it so easy to understand!"));
        video3.AddComment(new Comment("Mason", "You did it wrong :| "));
        

        List<Video> videos = new List<Video>();
        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);


        foreach (Video video in videos)
        {
            Console.WriteLine("");
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLength()} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");
            

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"{comment.GetCommentName()}: {comment.GetCommentText()}");
            }

            Console.WriteLine("--------------------");
        }
    }
}