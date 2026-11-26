using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using FeatureBrowser.Interaction;
using FeatureBrowser.Properties;
using Infragistics.Win.AppStyling;
using Microsoft.Win32;
using System.Diagnostics;

namespace FeatureBrowser
{
    static class Program
    {
        #region Main

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Load the IG isl File
            Infragistics.StyleLibrary.GetStyleLibrary style = new Infragistics.StyleLibrary.GetStyleLibrary();
            string islFile = style.GetIsl();
             //Dim foldPath As String = "Styles\"
            Infragistics.Win.AppStyling.StyleManager.Load(islFile,true);
            try
            {
                //Application.EnableVisualStyles();
                //Application.SetCompatibleTextRenderingDefault(false);

                // Create the main window and attach a controller to it.
                FeatureBrowser.UI.MainForm mainForm = new FeatureBrowser.UI.MainForm();
                FeatureBrowserController.AttachToView(mainForm);

                // Apply an application style.
                //const string APPSTYLIST_RESOURCEFILE = "FeatureBrowser.Resources.AppStyle.isl";
                //using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(APPSTYLIST_RESOURCEFILE))
                //    StyleManager.Load(stream, true);

                Application.Run(mainForm);
            }
            catch (Exception ex)
            {
                Debug.Fail("Fatal Error: " + ex);
            }
        }

        
        #endregion // Main

        #region ApplicationDataFolder

        //static string _applicationDataFolder;
        /// <summary>
        /// Returns the absolute path of the directory that contains the application's database.
        /// If the directory cannot be found, an exception is thrown.
        /// </summary>
        public static string ApplicationDataFolder
        {
            get
            {
                return Application.CommonAppDataPath; 
                /*
                if (String.IsNullOrEmpty(_applicationDataFolder))
                {
                    using (RegistryKey winDataDirKey = Registry.ClassesRoot.OpenSubKey(Settings.Default.DataDirectoryRegKey))
                    {
                        if (winDataDirKey == null)
                        {
                            MessageBox.Show(
                                Resources.ErrorMsg_MissingRegKey,
                                Resources.ErrorTitle_MissingRegKey,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                            throw new ApplicationException();
                        }

                        _applicationDataFolder = winDataDirKey.GetValue(String.Empty) as string;
                        if (_applicationDataFolder == null)
                            throw new ApplicationException(Resources.ErrorMsg_DataDirRegistryKeyIsMissing);

                        if (!Directory.Exists(_applicationDataFolder))
                            throw new DirectoryNotFoundException(Resources.ErrorMsg_DataDirDoesNotExist);
                    }
                }

                return  _applicationDataFolder;
                 */
            }
        }

        #endregion // ApplicationDataFolder

        #region SamplesRootFolder

        static string _samplesRootFolder;
        /// <summary>
        /// Returns the absolute path of the directory that contains the sample applications installed with NetAdvantage.
        /// If the directory cannot be found, an exception is thrown.
        /// </summary>
        public static string SamplesRootFolder
        {
            get
            {
                if (String.IsNullOrEmpty(_samplesRootFolder))
                    _samplesRootFolder = new DirectoryInfo(ApplicationDataFolder).Parent.FullName;

                return _samplesRootFolder;
            }
        }

        #endregion // SamplesRootFolder
    }
}