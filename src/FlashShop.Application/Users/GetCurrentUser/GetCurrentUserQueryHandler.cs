using FlashShop.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Users.GetCurrentUser
{
    internal sealed class GetCurrentUserQueryHandler(IAppDbContext db) : IRequestHandler<GetCurrentUserQuery, UserDto>
    {
        public Task<UserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken) =>        
            db.Users.AsNoTracking()
                .Where(x => x.Id == request.userId)
                .Select(x => new UserDto(x.Id, x.Email, x.CreatedAt))
                .FirstOrDefaultAsync(cancellationToken);
         
    }
}
