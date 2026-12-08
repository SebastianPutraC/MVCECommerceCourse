using System;
using System.Collections.Generic;
using System.Text;

namespace MVCECommerceCourse.DataAccess.DBInitializer
{
    public interface IDbInitializer
    {
        Task InitializeAsync();
    }
}
