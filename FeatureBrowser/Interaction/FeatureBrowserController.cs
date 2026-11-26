using System;
using System.Diagnostics;
using System.Windows.Forms;
using FeatureBrowser.Domain;
using FeatureBrowser.UI;

namespace FeatureBrowser.Interaction
{
    /// <summary>
    /// Provides application logic used between the domain classes and the user interface.
    /// </summary>
    class FeatureBrowserController
    {
        #region Data

        readonly IFeatureBrowserView _view;

        #endregion // Data

        #region Creation

        public static void AttachToView(IFeatureBrowserView view)
        {
            if (view == null)
                throw new ArgumentNullException("view");

            new FeatureBrowserController(view);
        }

        private FeatureBrowserController(IFeatureBrowserView view)
        {
            _view = view;
            _view.OpenSample += this.OnViewOpenSample;
            _view.RequestMatchingSamples += this.OnViewRequestMatchingSamples;

            CategoryCollection categories = Category.CreatePopulatedCategories();
            _view.SetDataSource(categories);
        }

        #endregion // Creation

        #region Event Handlers

        void OnViewRequestMatchingSamples(object sender, RequestMatchingSamplesEventArgs e)
        {
            e.MatchingSamples = Sample.FindMatchingSamples(e.SearchText);
        }

        void OnViewOpenSample(object sender, OpenSampleEventArgs e)
        {
            string filePath = null;

            switch (e.OpenSampleAs)
            {
                case OpenSampleAs.Executable:
                    if (e.Sample.ExecutableExists)
                        filePath = e.Sample.ExeFilePath;
                    break;

                case OpenSampleAs.CSharpSolution:
                    if (e.Sample.CsSolutionFileExists)
                        filePath = e.Sample.CsFilePath;
                    break;

                case OpenSampleAs.VBSolution:
                    if (e.Sample.VbSolutionFileExists)
                        filePath = e.Sample.VbFilePath;
                    break;

                default:
                    Debug.Fail("Unrecognized OpenSampleAs value: " + e.OpenSampleAs);
                    return;
            }

            if (String.IsNullOrEmpty(filePath))
            {
                MessageBox.Show(
                    FeatureBrowser.Properties.Resources.MsgBox_SampleDoesNotExist,
                    FeatureBrowser.Properties.Resources.MsgBox_SampleDoesNotExistTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);                
            }
            else
            {
                ProcessStartInfo processStartInfo = new ProcessStartInfo(filePath);
                processStartInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(filePath);
                Process.Start(processStartInfo);
            }
        }

        #endregion // Event Handlers
    }
}