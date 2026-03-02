using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NotificationDemo.Api.Data;
using NotificationDemo.Api.Services;

namespace MyApp.Controllers;

[Authorize] 
[Route("api/[controller]")]
public class ProductController(AppDbContext context, NotificationService notifService, UserManager<IdentityUser> userManager) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] string productName)
    {

        var product = new NotificationDemo.Api.Core.Entities.Product { Name = productName };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var senderUsername = User.Identity?.Name ?? "System";

        var admins = await userManager.GetUsersInRoleAsync("Admin");
        var adminIds = admins.Select(a => a.Id).ToList();

        if (adminIds.Any())
        {
            await notifService.SendNotificationAsync(
                title: "New Product Alert",
                message: $"{senderUsername} added product '{productName}'.",
                entityType: "product",
                entityId: product.Id.ToString(),
                userIds: adminIds
            );
        }

        return Ok();
    }
}