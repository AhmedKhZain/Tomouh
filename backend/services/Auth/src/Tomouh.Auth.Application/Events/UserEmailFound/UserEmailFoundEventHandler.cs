using MediatR;
using Microsoft.Extensions.Options;
using Tomouh.Auth.Application.Common;
using Tomouh.Auth.Domain.Events;
using Tomouh.Shared.Kernel.Features;

namespace Tomouh.Auth.Application.Events.UserEmailFound;

public class UserEmailFoundEventHandler(
    //IUserInterestRepository _userInterestRepository,
    ICacheService _cacheService,
    IOptions<AuthenticationOptions> authenticationOptions
    ) : INotificationHandler<UserEmailFoundEvent>
{
    private readonly AuthenticationOptions _authenticationOptions = authenticationOptions.Value;

    public async Task Handle(UserEmailFoundEvent notification, CancellationToken cancellationToken)
    {
        await _cacheService.SetAsync(
                cacheKey: $"{_authenticationOptions.UserOptimisticLoadingCachePrefix}{notification.User.MainEmail.Email}",
                notification.User,
                expiration: _authenticationOptions.UserOptimisticLoadingCacheExpiration
            );

        //var userInterests = await _userInterestRepository.GetAll(
        //    userId: notification.User.Id,
        //    page: 0,
        //    pageSize: 24);

        //if (userInterests.Any())
        //{
        //    await _cacheService.SetAsync(
        //        cacheKey: $"UserInterests:userId:{notification.User.Id}",
        //        userInterests,
        //        UserOptimisticLoadingCacheExpiration);
        //}

    }
}
