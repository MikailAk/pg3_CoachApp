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
        public async Task<IActionResult> Create([FromBody]CreatePlayerRequest request) {
            var response = await service.CreatePlayerAsync(request);

            return Ok(response);
        }

        [Authorize(Policy = "ReadPlayerCount")]
        [HttpGet("playercount")]
        public async Task<IActionResult> GetCount() {
            int response = await service.GetPlayerCountAsync();

            return Ok(response);
        }

        [Authorize(Policy = "PlayerFullAccess")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute]string id) {
            var response = await service.GetPlayerAsync(id);

            return Ok(response);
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
            var response = await service.GetAllPlayersAsync();

            return Ok(response);
        }

        [Authorize(Policy = "PlayerFullAccess")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayer([FromRoute] string id){
            try{
                await service.DeletePlayerAsync(id);

                return NoContent();
            }
            catch(Exception ex){
                return BadRequest(ex.Message);
            }
        }
    }
}
