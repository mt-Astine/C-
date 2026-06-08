using System;
public class Bunny
{
  public string Name { get; set; }
  public bool LikesCarrots { get; set; }
  public bool LikesHumans { get; set; }
  
  public Bunny (string name, bool likesCarrots, bool likesHumans)
  {
    Name = name;
    LikesCarrots = likesCarrots;
    LikesHumans = likesHumans;
  }
}
class Program
{
  public static void Main()
  {
    Bunny b1 = new Bunny("Fluffy", true, true); // This bunny likes both carrots and humans
    Bunny b2 = new Bunny("Julie", true, false); // This bunny likes carrots but not humans

    Console.WriteLine($"Bunny 1: Name={b1.Name}, LikesCarrots={b1.LikesCarrots}, LikesHumans={b1.LikesHumans}");
    Console.WriteLine($"Bunny 2: Name={b2.Name}, LikesCarrots={b2.LikesCarrots}, LikesHumans={b2.LikesHumans}");
    
  }
}

