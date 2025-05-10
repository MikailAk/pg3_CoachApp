using System;

namespace CoachApp.Player.Contracts;

public class PlayerStorage
{
    public string id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public int Number { get; set; }
}
