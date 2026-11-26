using Microsoft.AspNetCore.Mvc;
using API.Interfaces;
using API.Dtos;
using AutoMapper;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController(IItemService _itemService, IMapper _mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ItemDto>>> GetAll()
    {
        // Service lataa Categoryn ja Copiesin (Include), joten
        // AutoMapper saa niistä CategoryNamen, Categoryn ja CopyCountin
        var items = await _itemService.GetAll();

        return Ok(_mapper.Map<List<ItemDto>>(items));
    }
}