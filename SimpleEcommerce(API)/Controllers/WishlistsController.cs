using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;




[ApiController]
[Route("api/wishlists")]
public class WishlistsController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistsController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    [HttpPost("add")]
    public async Task<IActionResult> Add(int userId, int productId)
    {
        var result = await _wishlistService.AddAsync(userId, productId);

        if (result == null)
        {
            return BadRequest("Cannot add to wishlist");
        }

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var wishlists = await _wishlistService.GetAllAsync();
        if(wishlists == null || !wishlists.Any())
        {
            return NotFound("No wishlists found");
        }
        return Ok(wishlists);
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetUserWishlist(int userId)
    {
        var wishlist = await _wishlistService.GetByUserIdAsync(userId);

        if (!wishlist.Any())
        {
            return NotFound("Wishlist is empty");
        }

        return Ok(wishlist);
    }

    [HttpDelete]
    public async Task<IActionResult> Remove(int userId, int productId)
    {
        var removed = await _wishlistService.RemoveAsync(userId, productId);

        if (!removed)
        {
            return NotFound("Wishlist item not found");
        }

        return Ok("The wishlist Removed successfully.");
    }
}
