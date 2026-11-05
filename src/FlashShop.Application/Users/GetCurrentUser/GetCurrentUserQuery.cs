using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Users.GetCurrentUser
{
    public sealed record UserDto(int Id, string Email, DateTime CreatedAt);
    public sealed record GetCurrentUserQuery(int userId) : IQuery<UserDto?>;
    

}
