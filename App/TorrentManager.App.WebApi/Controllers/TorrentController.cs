using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TorrentManager.Application.Commands;
using TorrentManager.Application.Interfaces;

namespace TorrentManager.App.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TorrentController : Controller
    {
        protected ITorrentService _torrentService;
        public TorrentController(ITorrentService torrentService)
        {
            _torrentService = torrentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] TorrentCommand torrentCommand)
        {
            await _torrentService.RequestDownload(torrentCommand.Magnet, torrentCommand.PathName);

            return Ok();
        }
    }
}
