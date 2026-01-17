using CarBook.Application.Features.CQRS.Commands.BannerCommands;
using CarBook.Application.Features.CQRS.Handlers.BannerHandlers;
using CarBook.Application.Features.CQRS.Queries.BannerQueries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarBook.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BannersController : ControllerBase
    {
        private readonly GetBannerQueryHandler _getBannerQueryHandler;
        private readonly GetBannerByIdQueryHandler _getBannerByIdQueryHandler;
        private readonly CreateBannerCommandHandler _createBannerCommandHandler;
        private readonly UpdateBannerCommandHandler _updateBannerCommandHandler;
        private readonly RemoveBannerCommandHandler _removeBannerCommandHandler;
        public BannersController(GetBannerQueryHandler getBannerQueryHandler,
                                 GetBannerByIdQueryHandler getBannerByIdQueryHandler,
                                 CreateBannerCommandHandler createBannerCommandHandler,
                                 UpdateBannerCommandHandler updateBannerCommandHandler,
                                 RemoveBannerCommandHandler removeBannerCommandHandler)
        {
            _getBannerQueryHandler = getBannerQueryHandler;
            _getBannerByIdQueryHandler = getBannerByIdQueryHandler;
            _createBannerCommandHandler = createBannerCommandHandler;
            _updateBannerCommandHandler = updateBannerCommandHandler;
            _removeBannerCommandHandler = removeBannerCommandHandler;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBanners()
        {
            var banners = await _getBannerQueryHandler.Handle();
            return Ok(banners);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBannerById(int id)
        {
            var banner = await _getBannerByIdQueryHandler.Handle(new GetBannerByIdQuery(id));
            return Ok(banner);
        }
        [HttpPost]
        public async Task<IActionResult> CreateBanner([FromBody] CreateBannerCommand command)
        {
            await _createBannerCommandHandler.Handle(command);
            return Ok("New Banner has been added successfully");
        }
        [HttpDelete]
        public async Task<IActionResult> RemoveBanner([FromQuery] int id)
        {
            await _removeBannerCommandHandler.Handle(new RemoveBannerCommand(id));
            return Ok("Banner has been removed successfully");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateBanner([FromBody] UpdateBannerCommand command)
        {
            await _updateBannerCommandHandler.Handle(command);
            return Ok("Banner has been updated successfully");
        }
    }
}
