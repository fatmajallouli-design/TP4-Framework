using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Services;

public class RegistrationService(
    UserManager<ApplicationUser> users,
    IGenericRepository<Customer> customers,
    ILogger<RegistrationService> logger)
{
    public async Task<IdentityResult> RegisterAsync(
        ApplicationUser user, string password)
    {
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
            return result;

        var customer = new Customer
        {
            Name = user.Email!,
            Email = user.Email,
            MembershipTypeId = 1
        };

        bool customerCreated = false;

        try
        {
            await customers.AddAsync(customer);
            await customers.SaveChangesAsync();
            customerCreated = true;

            user.CustomerId = customer.Id;
            result = await users.UpdateAsync(user);

            if (result.Succeeded)
                result = await users.AddToRoleAsync(user, "Customer");

            if (result.Succeeded)
                return result;
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Échec de l'inscription pour le compte {UserId}.", user.Id);
            result = IdentityResult.Failed(new IdentityError
            {
                Description = "Impossible de créer ou de lier le profil client."
            });
        }

        if (customerCreated)
        {
            try
            {
                customers.Remove(customer);
                await customers.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(ex, "Impossible d'annuler la création du client {CustomerId}.", customer.Id);
            }
        }

        try
        {
            var deletion = await users.DeleteAsync(user);
            if (!deletion.Succeeded)
                logger.LogError("Impossible d'annuler la création du compte {UserId}.", user.Id);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Impossible d'annuler la création du compte {UserId}.", user.Id);
        }

        return result;
    }
}