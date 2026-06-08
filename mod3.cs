using System;
public class Bunny
{
  public string Name { get; set; }
  public bool LikesCarrots { get; set; }
  public bool LikesHumans { get; set; }
  
  public Bunny (string name = "Fluffy", bool likesCarrots = true, bool likesHumans = true)//all parameters have default values, so this 
  // constructor can be called with 0, 1, 2, or 3 arguments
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
    //Just playing around the default values, each object only having 2 of the 3 parameters set, and the remaining one taking the default value
    Bunny b1 = new Bunny(); // This bunny likes both carrots and humans
    b1.LikesCarrots = false; // This bunny does not like carrots
    b1.LikesHumans = false; // This bunny does not like humans
    Bunny b2 = new Bunny("Benny", true);
    Bunny b3 = new Bunny("Burnaby");
    b3.LikesHumans = false; // This bunny does not like humans
    Console.WriteLine($"Bunny 1: Name={b1.Name}, LikesCarrots={b1.LikesCarrots}, LikesHumans={b1.LikesHumans}");
    Console.WriteLine($"Bunny 2: Name={b2.Name}, LikesCarrots={b2.LikesCarrots}, LikesHumans={b2.LikesHumans}");
    Console.WriteLine($"Bunny 3: Name={b3.Name}, LikesCarrots={b3.LikesCarrots}, LikesHumans={b3.LikesHumans}");

   

  }
}

