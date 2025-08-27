using System.Collections.Generic;

namespace Project.Model.Model.CategoryModel
{
    public class CategoryGroupModel
    {
        public string Name { get; set; }
        public string Acronym { get; set; }
        public string Description { get; set; }
        public List<int> CategoryIds { get; set; } = new List<int>();
    }
}
