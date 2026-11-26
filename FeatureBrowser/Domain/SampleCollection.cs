using System;
using System.Collections.Generic;
using System.Text;

namespace FeatureBrowser.Domain
{
    /// <summary>
    /// Stores a list of Sample objects.
    /// </summary>
    public class SampleCollection : List<Sample>
    {
        public SampleCollection(int initialCapacity)
            : base(initialCapacity)
        {
        }

        /// <summary>
        /// Returns the Sample with the specified ID, or null.
        /// </summary>
        /// <param name="id">The sample id to search for.</param>
        internal Sample FindByID(int id)
        {
            foreach (Sample sample in this)
                if (sample.ID == id)
                    return sample;

            return null;
        }
    }
}