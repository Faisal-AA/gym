using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace gym.Models.ViewModels
{
    public class GymFilterVM
    {
        public string City { get; set; }          // فلتر Dropdown
        public string ManagerName { get; set; }   // فلتر نصّي
        public string Keyword { get; set; }       // بحث عام

        public List<SelectListItem> CityOptions { get; set; } = new();
        public List<Gym> Results { get; set; } = new();
    }
}
