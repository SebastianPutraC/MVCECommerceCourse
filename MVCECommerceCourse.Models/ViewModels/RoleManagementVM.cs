using Microsoft.AspNetCore.Mvc.Rendering;

namespace MVCECommerceCourse.Models.ViewModels
{
    public class RoleManagementVM
    {
        public ApplicationUser ApplicationUser { get; set; }
        public IEnumerable<SelectListItem> RoleList { get; set; }
    }
}
