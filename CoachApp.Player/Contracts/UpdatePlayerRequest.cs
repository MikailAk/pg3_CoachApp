using System;

namespace CoachApp.Player.Contracts;

public class UpdatePlayerRequest
{
    public string? Position { get; set; }
    public int? Number { get; set; }
}
