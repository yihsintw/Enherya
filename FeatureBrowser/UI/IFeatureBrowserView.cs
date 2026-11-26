using System;
using FeatureBrowser.Domain;

namespace FeatureBrowser.UI
{
    interface IFeatureBrowserView
    {
        /// <summary>
        /// Assigns the view a set of Categories to display.
        /// </summary>
        /// <param name="categories">All categories to display.</param>
        void SetDataSource(CategoryCollection categories);

        /// <summary>
        /// Raised when a product sample application should be be opened.
        /// </summary>
        event EventHandler<OpenSampleEventArgs> OpenSample;

        /// <summary>
        /// Raised when the user is looking for samples that relate to a search string.
        /// The event handling method is expected to populate the event argument's 
        /// MatchingSamples collection with the results.
        /// </summary>
        event EventHandler<RequestMatchingSamplesEventArgs> RequestMatchingSamples;

    }
}