using catchupplatform2.News.Domain.Services;
using catchupplatform2.News.Interfaces.REST.Resource;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using catchupplatform2.News.Interfaces.REST.Transform;
using catchupplatform2.News.Domain.Queries;
using System.Net.Mime;
namespace catchupplatform2.News.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Favorite Sources")]
public class FavoriteSourcesController(
    IFavoriteSourceCommandService favoriteSourceCommandService,
    IFavoriteSourceQueryService favoriteSourceQueryService
    ) : ControllerBase
{
    [HttpPost]
    [SwaggerOperation(
        
        Summary = "Create a favorite source",
        Description = "Create a favorite source",
        OperationId = "CreateFavoriteSource"
    )]
    [SwaggerResponse(201, "The favorite source was created successfully", typeof(CreateFavoriteSourceResource))]
    [SwaggerResponse(400, "The favorite source was not created successfully")]
    public async Task<IActionResult> CreateFavoriteSource([FromBody] CreateFavoriteSourceResource resource)
    {
      var createFavoriteSourceCommand = CreateFavoriteSourceCommandFromResourceAssembler.ToCommandFromResource(resource);
       var result = await favoriteSourceCommandService.Handle(createFavoriteSourceCommand);
       if (result == null) return BadRequest();
       return CreatedAtAction("GetFavoriteSourceById", new { id = result.Id }, FavoriteSourceResourceFromEntityAssembler.ToResourceFromEntity(result));
    }
    
    
    private async Task<ActionResult> GetFavoriteSourceByNewsApiKeyAndSourceID(string newsApiKey, string sourceId)
    {
        var getFavoriteSourceByNewsApiKeyAndSourceIdQuery = new GetFavoriteSourceByNewsApiKeyAndSourceIdQuery(newsApiKey, sourceId);
        var result = await favoriteSourceQueryService.Handle(getFavoriteSourceByNewsApiKeyAndSourceIdQuery);
        if (result == null) return NotFound();
        var resource = FavoriteSourceResourceFromEntityAssembler.ToResourceFromEntity(result);
        return Ok(resource);
    }
    
    private async Task<ActionResult> GetAllFavoriteSourcesByNewsApiKey(string newsApiKey)
    {
        var getAllFavoriteSourceByNewsApiKeyQuery = new GetAllFavoriteSourceByNewsApiKeyQuery(newsApiKey);
        var result = await favoriteSourceQueryService.Handle(getAllFavoriteSourceByNewsApiKeyQuery);
        
        var resources = result.Select(FavoriteSourceResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(resources);
    }
    
    [HttpGet]
    [ SwaggerOperation(
        
        Summary = "Get all favorite sources by News API key",
        Description = "Get all favorite sources by News API key",
        OperationId = "GetFavoriteSourceFromQuery"
    )]
    [SwaggerResponse(200, "the favorite sources were retrieved successfully", typeof(FavoriteSourceResource))
    ]
    public async Task<ActionResult> GetFavoriteSourceFromQuery([FromQuery] string newsApiKey, [FromQuery] string sourceId="")
    {
        return string.IsNullOrEmpty(sourceId) 
            ? await GetAllFavoriteSourcesByNewsApiKey(newsApiKey) 
            : await GetFavoriteSourceByNewsApiKeyAndSourceID(newsApiKey, sourceId);
    }
    
    [HttpGet("{id}")]
    [ SwaggerOperation(
        
        Summary = "Get favorite source by Id",
        Description = "Get favorite source by Id",
        OperationId = "GetFavoriteSourceById"
    )]
    [SwaggerResponse(200, "the favorite source was retrieved successfully", typeof(FavoriteSourceResource))]
    public async Task<ActionResult> GetFavoriteSourceById([FromRoute] int id)
    {
        var getFavoriteSourceByIdQuery = new GetFavoriteSourceByIdQuery(id);
        var result = await favoriteSourceQueryService.Handle(getFavoriteSourceByIdQuery);
        if (result == null) return NotFound();
        var resource = FavoriteSourceResourceFromEntityAssembler.ToResourceFromEntity(result);
        return Ok(resource);
    }
    
    
    
}