using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WhatsappCloudApp.Server.Service.BlockService;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "isEmploy, isAdmin")]
    public class BlockController : ControllerBase
    {
        private readonly IBlockService _blockService;

        public BlockController(IBlockService blockService)
        {
            _blockService = blockService;
        }
        
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _blockService.GetAllPhonesBlocked());
        }
        [HttpGet("{number}")]
        public async Task<IActionResult> CheckIsBlock(string number)
        {
            return Ok(await _blockService.IsNumberBlocked(number));
        }
        [HttpPost]
        public async Task<IActionResult> Postblock(BlockDTO blockDTO)
        {
            if (blockDTO == null)
            {
                return BadRequest();

            }
            await _blockService.blockNumber(blockDTO);
            return Ok(blockDTO);
        }
        [HttpDelete("{number}")]
        public async Task<IActionResult> Deblock(string number)
        {
           await _blockService.DeBLockNumber(number);
            return Ok();
        }
    }
}
