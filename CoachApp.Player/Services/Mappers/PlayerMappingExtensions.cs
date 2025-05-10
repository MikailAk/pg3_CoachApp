using System;
using CoachApp.Player.Contracts;

namespace CoachApp.Player.Services.Mappers;

public static class PlayerMappingExtensions
{
    public static PlayerStorage MapToStorage(this CreatePlayerRequest request)
    {
        return new PlayerStorage
        {
            FullName = $"{request.FirstName} {request.LastName}",
            Position = request.Position,
            Number = request.Number
        };
    }

    public static PlayerResponse MapToResponse(this PlayerStorage storage)
    {
        return new PlayerResponse
        {
            Id = storage.id,
            FullName = storage.FullName,
            Position = storage.Position,
            Number = storage.Number
        };
    }
}
