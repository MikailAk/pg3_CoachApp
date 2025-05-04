using System;

namespace CoachApp.Player.Contracts;

public class PlayerResponse
{
    public string Id { get; set; }
    public string FullName { get; set; }
    public string Position { get; set; }
    public int Number { get; set; }
}