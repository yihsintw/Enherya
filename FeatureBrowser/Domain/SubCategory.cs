namespace FeatureBrowser.Domain
{
    /// <summary>
    /// Represents a named subcategory, which contains a list of samples.
    /// </summary>
    public class SubCategory
    {
        public readonly bool ContainsFeaturedSamples;
        public readonly string Description;
        public readonly string DisplayName;
        public readonly int ID;
        public readonly SampleCollection Samples;
        public readonly int VisibleIndex; 

        public SubCategory(int id, string displayName, int visibleIndex, string description, bool containsFeaturedSamples)
        {
            this.ID = id;
            this.DisplayName = displayName;
            this.VisibleIndex = visibleIndex;
            this.Description = description;
            this.ContainsFeaturedSamples = containsFeaturedSamples;
            this.Samples = new SampleCollection(100);
        }
    }
}