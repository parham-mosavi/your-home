using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Interfaces;

public interface IUserRepository
{
    public Task<UpdateResult?> UpdateByIdAsync(string userId, UpdateDto updateDto, CancellationToken cancellationToken);
}
