using System;
using FeatureBrowser.Domain;

namespace FeatureBrowser.UI
{
    public class OpenAppCodeEventArgs : EventArgs
    {
        OpenSampleAs _openSampleAs;
        Sample _sample;

        public OpenAppCodeEventArgs(Sample sample, OpenSampleAs openSampleAs)
        {
            _sample = sample;
            _openSampleAs = openSampleAs;
        }

        /// <summary>
        /// Indicates how to open the sample.
        /// </summary>
        public OpenSampleAs OpenSampleAs
        {
            get { return _openSampleAs; }
        }

        /// <summary>
        /// The sample to open.
        /// </summary>
        public Sample Sample
        {
            get { return _sample; }
        }
    }

    #region OpenSampleEventArgs
    public class OpenSampleEventArgs : EventArgs
    {
        OpenSampleAs _openSampleAs;
        Sample _sample;

        public OpenSampleEventArgs(Sample sample, OpenSampleAs openSampleAs)
        {
            _sample = sample;
            _openSampleAs = openSampleAs;
        }

        /// <summary>
        /// Indicates how to open the sample.
        /// </summary>
        public OpenSampleAs OpenSampleAs 
        {
            get { return _openSampleAs; }
        }

        /// <summary>
        /// The sample to open.
        /// </summary>
        public Sample Sample 
        {
            get { return _sample; }
        }
    }

    public enum OpenSampleAs
    {
        Executable,
        AppCode,
        CSharpSolution,
        VBSolution
    }

    #endregion // OpenSampleEventArgs

    #region RequestMatchingSamplesEventArgs

    public class RequestMatchingSamplesEventArgs : EventArgs
    {
        string _searchText;
        SampleCollection _matchingSamples;

        public RequestMatchingSamplesEventArgs(string searchText)
        {
            _searchText = searchText;
        }

        public string SearchText
        { 
            get { return _searchText; } 
        }

        public SampleCollection MatchingSamples 
        {
            get { return _matchingSamples; }
            set { _matchingSamples = value; }
        }
    }

    #endregion // RequestMatchingSamplesEventArgs

    #region SampleSelectedEventArgs

    public class SampleSelectedEventArgs : EventArgs
    {
        Sample _sample;

        public SampleSelectedEventArgs(Sample sample)
        {
            _sample = sample;
        }

        public Sample Sample 
        { 
            get { return _sample; } 
        }
    }

    #endregion // SampleSelectedEventArgs
}