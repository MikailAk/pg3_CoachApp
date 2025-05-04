using System;

namespace CoachApp.Player.Contracts;

public class CreatePlayerRequest
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Position { get; set; }
    public int Number { get; set; }
}
