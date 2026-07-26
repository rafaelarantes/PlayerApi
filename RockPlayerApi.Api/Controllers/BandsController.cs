using Microsoft.AspNetCore.Mvc;
using RockPlayerApi.Application.Catalog;

namespace RockPlayerApi.Api.Controllers;

[Route("bands")]
public sealed class BandsController(BandService bandService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<string>>> GetBands()
    {
        var result = await bandService.GetBandsAsync();

        return ToActionResult(result);
    }
}
