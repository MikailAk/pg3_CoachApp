using System.Runtime.CompilerServices;
using CoachApp.Player.Contracts;
using CoachApp.Player.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoachApp.Player.Api.Controllers
{
    [Route("api/players")]
    [ApiController]
    public class PlayerController(IPlayerService service) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreatePlayerRequest request) {
            var response = await service.CreatePlayerAsync(request);

            return Ok(response);
        }

        [HttpGet("playercount")]
        public async Task<IActionResult> GetCount() {
            int response = await service.GetPlayerCountAsync();

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute]string id) {
            var response = await service.GetPlayerAsync(id);

            return Ok(response);
        }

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

        [HttpGet]
        public async Task<IActionResult> GetAllPlayers() {
            var response = await service.GetAllPlayersAsync();

            return Ok(response);
        }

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
