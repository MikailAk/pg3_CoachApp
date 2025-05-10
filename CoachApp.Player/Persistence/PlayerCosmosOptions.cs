using System;

namespace CoachApp.Player.Persistence;

public class PlayerCosmosOptions
{
    public string ConnectionString { get; set; }= string.Empty;
    public string DatabaseName { get; set; }= string.Empty;
    public string ContainerName { get; set; }= string.Empty;    
}
