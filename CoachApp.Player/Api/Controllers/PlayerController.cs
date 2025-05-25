using System.Runtime.CompilerServices;
using CoachApp.Player.Contracts;
using CoachApp.Player.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoachApp.Player.Api.Controllers
{
    [Route("api/players")]
    [Authorize]
    [ApiController]
    public class PlayerController(IPlayerService service) : ControllerBase
    {
        [Authorize(Policy = "PlayerFullAccess")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePlayerRequest request) {
            try
            {
                var response = await service.CreatePlayerAsync(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong: " + ex.Message);
            }
        }

        [Authorize(Policy = "ReadPlayerCount")]
        [HttpGet("playercount")]
        public async Task<IActionResult> GetCount()
        {
            try
            {
                int response = await service.GetPlayerCountAsync();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong: " + ex.Message);
            }
        }

        [Authorize(Policy = "PlayerFullAccess")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute]string id) {
            try
            {
                var response = await service.GetPlayerAsync(id);

                if (response == null) return NotFound("Player not found");

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong: " + ex.Message);
            }
        }

        [Authorize(Policy = "PlayerFullAccess")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute] string id, [FromBody] UpdatePlayerRequest request)
        {
            try{
            await service.UpdatePlayerAsync(id, request);

            return Ok();
            }
            catch(Exception ex){
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = "PlayerFullAccess")]
        [HttpGet]
        public async Task<IActionResult> GetAllPlayers() {
            try {
                var response = await service.GetAllPlayersAsync();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong: " + ex.Message);
            }
        }

        [Authorize(Policy = "PlayerFullAccess")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayer([FromRoute] string id){
            try{
                await service.DeletePlayerAsync(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest("Something went wrong: " + ex.Message);
            }
        }
    }
}
