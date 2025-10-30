//Objective: Build a flexible media player using interfaces.
//•Create a "MediaPlayer" interface with Play, Pause, Stop methods • Implement in AudioPlayer and VideoPlayerclasses

//• Create interfaces: IFlyable, ISwimmable, IDrivable
//• Implement these interfaces in appropriate classes


using System;

/// <summary>
/// Interface for media player  containing Play,Pause and  Stop implementaions
/// </summary>
interface IMediaPlayer
{
    void Play();
    void Pause();
    void Stop();
}


/// <summary>
/// Audio Player inheriting  Interface MediaPlayer
/// </summary>
class AudioPlayer : IMediaPlayer
{
    public string? audio { get; set; }

    ///Implementations of Play,Pause and Stop method from interface
    public void Play()
    {
        Console.WriteLine($"{audio} is Playing...");

    }

    public void Pause()
    {
        Console.WriteLine($"{audio} is Paused...");
    }

    public void Stop()
    {
        Console.WriteLine($"{audio} is Stopped...\n");

    }



}
/// <summary>
/// Video Player inheriting  Interface MediaPlayer
/// </summary>
class VideoPlayer : IMediaPlayer
{
    public string? video { get; set; }

    ///Implementations of Play,Pause and Stop method from interface

    public void Play()
    {
        Console.WriteLine($"{video} is Playing...");

    }

    public void Pause()
    {
        Console.WriteLine($"{video} is Paused...");
    }

    public void Stop()
    {
        Console.WriteLine($"{video} is Stopped...");

    }



}




class Program
{
    //Main method to create objects and invoke the corresponding audioplayer and videoplayer methods
    static void Main()
    {
        //Interface array of type IMediaPlayer interface
        IMediaPlayer[] mediaplayer = { new AudioPlayer { audio = "Rato ra Chandra Audio" }, new VideoPlayer { video = "Balidaan video" } }; //object initializer of AudioPlayer and VideoPlayer class
   

        foreach (IMediaPlayer media in mediaplayer)
        {
            media.Play();
            media.Pause();
            media.Stop();

        }




    }
}