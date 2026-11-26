using System;
using System.Diagnostics;
using System.IO;
using FeatureBrowser.Data;

namespace FeatureBrowser.Domain
{
    /// <summary>
    /// Represents a sample application that demonstrates a feature of a WinForms control/component.
    /// </summary>
    public class Sample
    {
        #region Data

        public readonly string CsFilePath;
        public readonly string Description;
        public readonly string DisplayName;
        public readonly string ExeFilePath;        
        public readonly bool IsFeatured;
        public readonly bool IsNew;
        public readonly SubCategory SubCategory;
        public readonly string VbFilePath;
        public readonly string AppCode;
        public readonly int VisibleIndex;

        #endregion // Data

        #region Creation

        public Sample(int id, string displayName, int visibleIndex, string description, string exeFilePath, bool isFeatured, bool isNew, string csFilePath, string vbFilePath, SubCategory subcategory,string appCode)
        {
            try
            {
                DisplayName = displayName;
                VisibleIndex = visibleIndex;
                Description = description;
                IsFeatured = isFeatured;
                IsNew = isNew;
                SubCategory = subcategory;

                _id = id;
                _prefixedDisplayName = String.Format("[{0}] {1}", this.SubCategory.DisplayName, this.DisplayName);

                ExeFilePath = Path.Combine(Program.SamplesRootFolder, exeFilePath);
                AppCode = (appCode + "").Trim();
                //Debug.Assert(this.ExecutableExists, string.Format("The '{0}' sample EXE does not exist.", this.ExeFilePath));

                if (csFilePath.StartsWith("\\") || csFilePath.StartsWith("/"))
                    csFilePath = csFilePath.Remove(0, 1);

                CsFilePath = Path.Combine(Program.SamplesRootFolder, csFilePath);
                //Debug.Assert(this.CsSolutionFileExists, string.Format("The '{0}' sample C# solution file does not exist.", this.CsFilePath));

                if (!String.IsNullOrEmpty(vbFilePath))
                {
                    if (vbFilePath.StartsWith("\\") || vbFilePath.StartsWith("/"))
                        vbFilePath = vbFilePath.Remove(0, 1);

                    VbFilePath = Path.Combine(Program.SamplesRootFolder, vbFilePath);
                    //Debug.Assert(this.VbSolutionFileExists, string.Format("The '{0}' sample VB.NET solution file does not exist.", this.VbFilePath));
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public static SampleCollection FindMatchingSamples(string searchTerms)
        {
            return Database.Instance.FindMatchingSamples(searchTerms);
        }

        #endregion // Creation

        #region Properties

        public bool CsSolutionFileExists 
        { 
            get { return File.Exists(this.CsFilePath); }
        }
        
        public bool ExecutableExists 
        { 
            get { return File.Exists(this.ExeFilePath); } 
        }

        public bool VbSolutionFileExists 
        { 
            get { return File.Exists(this.VbFilePath); } 
        }

        public bool AppCodeExists
        {
            get { return !String.IsNullOrEmpty(this.VbFilePath); }
        }

        #endregion // Properties

        #region Bindable Properties

        readonly int _id;
        readonly string _prefixedDisplayName;

        public int ID
        {
            get { return _id; }
        }

        public string PrefixedDisplayName
        {
            get { return _prefixedDisplayName; }
        }

        #endregion // Bindable Properties
    }
}