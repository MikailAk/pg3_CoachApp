using Duende.IdentityServer.Models;

namespace CoachApp.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        { 
            new IdentityResources.OpenId()
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
            {
                new ApiScope(
                    name: "coachapp.training.fullaccess",
                    displayName: "CoachApp Training API Full Access"
                    ),
                new ApiScope(
                    name: "coachapp.player.fullaccess",
                    displayName: "CoachApp Player API Full Access"
                ),
                new ApiScope(
                    name: "coachapp.training.readonly",
                    displayName: "CoachApp Training API Read-Only Access for Players"
                ),
                new ApiScope(
                    name: "coachapp.player.read.count",
                    displayName: "CoachApp Player API Read Access to playercount"
                )
             };

    public static IEnumerable<Client> Clients =>
        new Client[]
            {
                new Client{
                    ClientId = "postman-coach-client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = {new Secret("***REMOVED***".Sha256())},
                    AllowedScopes = {"coachapp.player.fullaccess", "coachapp.training.fullaccess", "coachapp.training.readonly","coachapp.player.read.count"}
                },new Client{
                    ClientId = "postman-player-client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = {new Secret("***REMOVED***".Sha256())},
                    AllowedScopes = {"coachapp.training.readonly"}
                },
                new Client{
                    ClientId = "training-client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = {new Secret("***REMOVED***".Sha256())},
                    AllowedScopes = {"coachapp.player.read.count"}
                }
             };
}