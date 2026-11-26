using System.Collections.Generic;

namespace FeatureBrowser.Domain
{
    /// <summary>
    /// Stores a list of Category objects.
    /// </summary>
    public class CategoryCollection : List<Category>
    {
        public CategoryCollection() : base(10)
        {
        }

        /// <summary>
        /// Returns the Category with the specified ID, or null.
        /// </summary>
        /// <param name="id">The category id to search for.</param>
        internal Category FindByID(int id)
        {
            foreach (Category category in this)
                if (category.ID == id)
                    return category;

            return null;
        }
    }
}