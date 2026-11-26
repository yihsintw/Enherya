namespace FeatureBrowser.Domain
{
    /// <summary>
    /// Represents a named top-level grouping.  A Category contains SubCategory objects.
    /// </summary>
    public class Category
    {
        public readonly string Description;
        public readonly string DisplayName;
        public readonly int ID;
        public readonly SubCategoryCollection SubCategories;
        public readonly int VisibleIndex;

        public Category(int id, string displayName, int visibleIndex, string description)
        {
            ID = id;
            DisplayName = displayName;
            VisibleIndex = visibleIndex;
            Description = description;
            SubCategories = new SubCategoryCollection(2);
        }

        /// <summary>
        /// Retrieves all of the data displayed in the user interface.
        /// </summary>
        public static CategoryCollection CreatePopulatedCategories()
        {
            return Data.Database.Instance.FetchApplicationData();
        }   
    }
}