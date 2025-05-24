using System;
using System.ComponentModel.DataAnnotations;

namespace CoachApp.Player.Contracts;

public class CreatePlayerRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public int Number { get; set; }

    public CreatePlayerRequest(string firstName, string lastName, string position, int number)
    {
        if (string.IsNullOrWhiteSpace(firstName) || firstName.Length < 2)
            throw new ArgumentException("First name must be at least 2 characters.");
        if (string.IsNullOrWhiteSpace(lastName) || lastName.Length < 2)
            throw new ArgumentException("Last name must be at least 2 characters.");
        if (string.IsNullOrWhiteSpace(position))
            throw new ArgumentException("Position is required.");
        if (number is < 1 or > 99)
            throw new ArgumentOutOfRangeException(nameof(number), "Number must be between 1 and 99.");

        FirstName = firstName;
        LastName = lastName;
        Position = position;
        Number = number;
    }
}
