using System;
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.JsonWebTokens;

namespace ECommerce.API.Authorization;

public record MinimumAgeRequirement(int MinimumAge) : IAuthorizationRequirement;

public class MinimumAgeHandler(TimeProvider time) : AuthorizationHandler<MinimumAgeRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MinimumAgeRequirement requirement)
    {
        /*
          Bu metot, kural denetimi yapar. Yani belirtilen yaştan büyük olup olmadığını kontrol eder.

        */
        var birthDate = context.User.FindFirst(JwtRegisteredClaimNames.Birthdate)?.Value;
        if (DateOnly.TryParseExact(birthDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthdate))
        {
            var today = DateOnly.FromDateTime(time.GetLocalNow().DateTime);
            var age = today.Year - birthdate.Year;

            if (birthdate.AddYears(age) > today)
            {
                age--;
            }

            if (age >= requirement.MinimumAge)
            {
                context.Succeed(requirement);
            }
        }

        return Task.CompletedTask;


    }
}

