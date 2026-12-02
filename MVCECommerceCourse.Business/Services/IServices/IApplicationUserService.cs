using MVCECommerceCourse.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVCECommerceCourse.Business.Services.IServices
{
    public interface IApplicationUserService
    {
        Task<ApplicationUser?> GetUserByIdAsync(string id);
    }
}
