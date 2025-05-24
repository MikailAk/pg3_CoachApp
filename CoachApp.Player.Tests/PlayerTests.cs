using CoachApp.Player.Contracts;

namespace CoachApp.Player.Tests;

public class PlayerTests
    {
        [Fact]
        public void GivenValidData_WhenCreatingPlayer_ThenObjectIsCreated()
        {
            var player = new CreatePlayerRequest("Cristiano", "Ronaldo", "Forward", 7);
            Assert.Equal("Cristiano", player.FirstName);
        }

        [Fact]
        public void GivenShortFirstName_WhenCreatingPlayer_ThenThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                new CreatePlayerRequest("C", "Ronaldo", "Forward", 7));
        }

        [Fact]
        public void GivenInvalidNumber_WhenCreatingPlayer_ThenThrowsException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new CreatePlayerRequest("Cristiano", "Ronaldo", "Forward", 0));
        }

        [Fact]
        public void GivenEmptyPosition_WhenCreatingPlayer_ThenThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                new CreatePlayerRequest("Cristiano", "Ronaldo", "", 7));
        }
    }
