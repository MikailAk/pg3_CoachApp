using CoachApp.Training.Contracts;
using CoachApp.Training.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoachApp.Training.Api.Controllers
{
    [Route("api/trainings")]
    [Authorize]
    [ApiController]
    public class TrainingController(ITrainingService service) : ControllerBase
    {
        [Authorize(Policy = "TrainingFullAccess")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTrainingRequest request)
        {
            try
            {
                var response = await service.CreateTrainingAsync(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = "TrainingFullAccess")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] string id)
        {
            try
            {
                var response = await service.GetTrainingByIdAsync(id);

                if (response == null) return NotFound("Training not found");

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong: " + ex.Message);
            }
        }

        [Authorize(Policy = "TrainingReadOnly")]
        [HttpGet("upcomingsessions")]
        public async Task<IActionResult> GetUpcomingTrainingSessions()
        {
            try
            {
                List<TrainingResponse> response = await service.GetUpcomingTrainingsAsync();

                if (response == null) return NotFound("No upcoming trainings");

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong: " + ex.Message);
            }
        }

        [Authorize(Policy = "TrainingFullAccess")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTraining([FromRoute] string id)
        {
            try
            {
                await service.DeleteTrainingById(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong: " + ex.Message);
            }
        }

        [Authorize(Policy = "TrainingFullAccess")]
        [HttpPost("videos/{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadTrainingVideo([FromRoute] string id, [FromForm] UploadTrainingVideoRequest request)
        {
            try
            {
                using var stream = request.Video.OpenReadStream();
                await service.UploadTrainingVideoAsync(id, stream);

                return Ok("Video uploaded succesfully");
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong: " + ex.Message);
            }
        }

        [Authorize(Policy = "TrainingReadOnly")]
        [HttpGet("videos/{id}")]
        public async Task<IActionResult> GetTrainingVideo([FromRoute] string id)
        {
            try
            {
                var response = await service.GetTrainingVideoByIdAsync(id);
                if (response == null) return NotFound("Video not found");

                return File(response, "video/mp4");
            }
            catch (Exception ex)
            {
                return BadRequest($"Something went wrong: {ex.Message}");
            }
        }

        [Authorize(Policy = "TrainingFullAccess")]
        [HttpGet("pastsessions")]
        public async Task<IActionResult> GetPastTrainingSession()
        {
            try
            {
                List<TrainingResponse> response = await service.GetPastTrainingsAsync();

                if (response == null) return NotFound("No past trainings");

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong: " + ex.Message);
            }
        }
    }
}
