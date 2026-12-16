using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Task3.Contexts;
using Task3.Models;

namespace Task3.Services
{
    public class RoleService(AppDbContext appDbContext)
    {
        public async Task<List<Role>> GetRolesAsync()
            => await appDbContext.Roles
                .ToListAsync();
    }
}
