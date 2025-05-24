using CoachApp.Training.Contracts;

namespace CoachApp.Training.Tests;

public class TrainingTests
    {
        [Fact]
        public void GivenValidData_WhenCreatingTraining_ThenObjectIsCreated()
        {
            var training = new CreateTrainingRequest("Passing Drill", DateTime.UtcNow.AddDays(1));
            Assert.Equal("Passing Drill", training.Subject);
        }

        [Fact]
        public void GivenShortSubject_WhenCreatingTraining_ThenThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                new CreateTrainingRequest("Hi", DateTime.UtcNow.AddDays(1)));
        }

        [Fact]
        public void GivenPastDate_WhenCreatingTraining_ThenThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                new CreateTrainingRequest("Dribbling", DateTime.UtcNow.AddDays(-1)));
        }
    }