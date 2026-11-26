using System.Collections.Generic;

namespace FeatureBrowser.Domain
{
    /// <summary>
    /// Stores a list of SubCategory objects.
    /// </summary>
    public class SubCategoryCollection : List<SubCategory>
    {
        public SubCategoryCollection(int initialCapacity)
            : base(initialCapacity)
        {
        }
        
        /// <summary>
        /// Returns the SubCategory that contains samples which are highlighted for this volume release.
        /// </summary>
        internal SubCategory FindFeaturedSamples()
        {
            foreach (SubCategory subcategory in this)
                if (subcategory.ContainsFeaturedSamples)
                    return subcategory;

            return null;
        }

        /// <summary>
        /// Returns the SubCategory with the specified ID, or null.
        /// </summary>
        /// <param name="id">The subcategory id to search for.</param>
        internal SubCategory FindByID(int id)
        {
            foreach (SubCategory subcategory in this)
                if (subcategory.ID == id)
                    return subcategory;

            return null;
        }
    }
}