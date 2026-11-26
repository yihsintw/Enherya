using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using FeatureBrowser.Domain;
using Infragistics.Win;
using Infragistics.Win.UltraWinExplorerBar;
using Infragistics.Win.UltraWinTree;

namespace FeatureBrowser.UI
{
    public partial class MainForm : Form, IFeatureBrowserView
    {
        #region Data

        readonly System.Windows.Forms.Timer _sampleOpeningTimer = new System.Windows.Forms.Timer();

        readonly SampleSearchControl _sampleSearchControl;

        readonly Dictionary<Sample, UltraTreeNode> _sampleToNodeMap = new Dictionary<Sample, UltraTreeNode>();

        #endregion // Data

        #region Constructor

        public MainForm()
        {
            InitializeComponent();

            _sampleOpeningTimer.Interval = 3000;
            _sampleOpeningTimer.Tick += this.OnSampleOpeningTimerTick;

            // We create the search control in code because it gets resized and moved
            // for no good reason when building the solution, if it is added at design-time.
            _sampleSearchControl = new SampleSearchControl();
            this.searchControlHost.Controls.Add(_sampleSearchControl);
            _sampleSearchControl.Dock = DockStyle.Fill;
            _sampleSearchControl.SampleSelected += delegate(object sender, SampleSelectedEventArgs e) { this.NavigateToSample(e.Sample); };
        }

        #endregion // Constructor

        #region IFeatureBrowserView Members

        public void SetDataSource(CategoryCollection categories)
        {
            const string NEW_ICON_RESFILE = "FeatureBrowser.Resources.NewSample.png";
            Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(NEW_ICON_RESFILE);
            Image newSampleImage = Image.FromStream(stream);

            // Create a group in the ExplorerBar for every category.
            foreach (Category category in categories)
            {
                UltraExplorerBarGroup group = new UltraExplorerBarGroup(category.DisplayName);
                this.categoryExplorer.Groups.Add(group);
                group.Expanded = false;
                group.Tag = category;
                group.Text = category.DisplayName;
                group.ToolTipText = category.Description;

                // Display the subcategories and samples in a tree.
                UltraTree tree = new UltraTree();
                group.Container.Controls.Add(tree);

                tree.AfterSelect += delegate { this.UpdateSelectedItem(tree); };
                tree.BeforeCollapse += delegate(object sender, CancelableNodeEventArgs e) { e.Cancel = true; };
                tree.KeyDown += this.tree_KeyDown;
                tree.DoubleClick += this.tree_DoubleClick;

                tree.CreationFilter = new NodeToolTipItemCreationFilter();
                tree.Dock = DockStyle.Fill;
                tree.HideSelection = false;
                tree.ScrollBounds = Infragistics.Win.UltraWinTree.ScrollBounds.ScrollToFill;
                tree.ShowLines = false;
                tree.ShowRootLines = false;
                tree.Tag = group;

                // Display each subcategory as a root-level node in the tree.
                foreach (SubCategory subcategory in category.SubCategories)
                {
                    UltraTreeNode rootNode = new UltraTreeNode();
                    tree.Nodes.Add(rootNode);
                    rootNode.Expanded = true;
                    rootNode.Override.NodeAppearance.FontData.Bold = DefaultableBoolean.True;
                    rootNode.Tag = subcategory;
                    rootNode.Text = subcategory.DisplayName;

                    // Create a child node for every sample.
                    foreach (Sample sample in subcategory.Samples)
                    {
                        UltraTreeNode sampleNode = new UltraTreeNode();
                        rootNode.Nodes.Add(sampleNode);
                        sampleNode.Tag = sample;
                        sampleNode.Text = sample.DisplayName;
                        sampleNode.Override.ReserveImageSpace = DefaultableBoolean.True;
                        if (sample.IsNew)
                            sampleNode.LeftImages.Add(newSampleImage);


                        // Create a link between the sample and its node
                        // so that we can easily look it up later.
                        if (!_sampleToNodeMap.ContainsKey(sample))
                            _sampleToNodeMap.Add(sample, sampleNode);
                    }
                }
            }
        }

        public event EventHandler<OpenSampleEventArgs> OpenSample;
        public event EventHandler<OpenAppCodeEventArgs> OpenAppCode;

        event EventHandler<RequestMatchingSamplesEventArgs> IFeatureBrowserView.RequestMatchingSamples
        {
            add { _sampleSearchControl.RequestMatchingSamples += value; }
            remove { _sampleSearchControl.RequestMatchingSamples -= value; }
        }

        #endregion // IFeatureBrowserView Members

        #region Event Handlers

        #region Buttons

        void launchButton_Click(object sender, EventArgs e)
        {
            if (SelectedSample != null)
                this.FireOpenSample(SelectedSample, OpenSampleAs.AppCode);
        }

        void csharpButton_Click(object sender, EventArgs e)
        {
            if (SelectedSample != null)
                this.FireOpenSample(SelectedSample, OpenSampleAs.CSharpSolution);
        }

        void vbButton_Click(object sender, EventArgs e)
        {
            if (SelectedSample != null)
                this.FireOpenSample(SelectedSample, OpenSampleAs.VBSolution);
        }

        #endregion // Buttons

        #region Category Explorer

        void categoryExplorer_SelectedGroupChanged(object sender, GroupEventArgs e)
        {
            if (e.Group.Container == null || e.Group.Container.Controls.Count == 0)
                return;

            UltraTree tree = e.Group.Container.Controls[0] as UltraTree;
            if (tree == null)
                return;

            if (tree.SelectedNodes.Count == 0)
                if(tree.Nodes.Count >0) tree.Nodes[0].Selected = true;
            else
                this.UpdateSelectedItem(tree);

            tree.BeginInvoke(new MethodInvoker(delegate { tree.Focus(); }));
        }

        #endregion // Category Explorer

        #region MainForm

        void MainForm_Load(object sender, EventArgs e)
        {
            this.selectedItemDescription.Value = FeatureBrowser.Properties.Resources.DescriptionBox_GettingStarted;

            this.VerifyEnabledStates();

            this.selectedItemDescription.Appearance.BackColor = Color.White;

            this.selectedItemName.Text = null;
        }

        #endregion // MainForm

        #region Timer

        void OnSampleOpeningTimerTick(object sender, EventArgs e)
        {
            _sampleOpeningTimer.Stop();
            this.Cursor = Cursors.Default;
        }

        #endregion // Timer

        #region UltraTrees

        void tree_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                UltraTree tree = sender as UltraTree;
                if (tree.ActiveNode != null && tree.ActiveNode.Tag is Sample)
                    this.FireOpenSample(tree.ActiveNode.Tag as Sample, OpenSampleAs.AppCode);
            }
        }

        void tree_DoubleClick(object sender, EventArgs e)
        {
            // Launch the sample under the mouse cursor.
            UltraTree tree = sender as UltraTree;
            Point pt = tree.PointToClient(Control.MousePosition);
            UltraTreeNode node = tree.GetNodeFromPoint(pt);
           
            if (node != null && node.Tag is Sample)
                this.FireOpenSample(node.Tag as Sample, OpenSampleAs.AppCode );
        }

        #endregion // UltraTrees

        #endregion // Event Handlers

        #region Private Methods

        void FireOpenSample(Sample sample, OpenSampleAs openSampleAs)
        {
            if (sample == null)
                throw new ArgumentNullException("sample");

            this.Cursor = Cursors.WaitCursor;
            _sampleOpeningTimer.Start();

            if (openSampleAs == OpenSampleAs.AppCode)
            {
                if (this.OpenAppCode != null)
                    this.OpenAppCode(this, new OpenAppCodeEventArgs(sample, openSampleAs));
                else
                    if (this.OpenSample != null)
                        this.OpenSample(this, new OpenSampleEventArgs(sample, OpenSampleAs.Executable));
            }
            else
            {
                if (this.OpenSample != null)
                    this.OpenSample(this, new OpenSampleEventArgs(sample, openSampleAs));
            }
            
            //if (this.OpenAppCode != null)
            //    this.OpenAppCode(this, new OpenAppCodeEventArgs(sample, openSampleAs));
        }

        void NavigateToSample(Sample sample)
        {
            UltraTreeNode node = _sampleToNodeMap[sample];
            UltraExplorerBarGroup categoryGroup = node.Control.Tag as UltraExplorerBarGroup;
            categoryGroup.Selected = true;
            node.Selected = true;
            node.Control.Focus();
            node.Control.ActiveNode = node;
            this.VerifyNodeIsInViewAsync(node);
        }

        /// <summary>
        /// Displays the selected item's name and description.
        /// </summary>
        void UpdateSelectedItem(UltraTree treeWithSelectedItem)
        {
            this.SelectedSample = null;

            if (treeWithSelectedItem.SelectedNodes.Count == 0)
                return;

            string name = null;
            string description = null;

            UltraTreeNode node = treeWithSelectedItem.SelectedNodes[0];
            if (node.Tag is SubCategory)
            {
                SubCategory subcategory = node.Tag as SubCategory;
                name = subcategory.DisplayName;
                description = subcategory.Description;
            }
            else if (node.Tag is Sample)
            {
                Sample sample = node.Tag as Sample;
                // One sample can appear in more than one place in the UltraTree, so we must
                // get the actual node under which this sample node lives for the true header.
                SubCategory physicalParent = node.Parent.Tag as SubCategory;
                name = String.Format(
                    "{0} {1} {2}",
                    physicalParent.DisplayName,
                    FeatureBrowser.Properties.Resources.SelectedSampleHeader_SubcategoryToSampleSeparator,
                    sample.DisplayName);

                description = sample.Description;

                this.SelectedSample = sample;
            }
            else
            {
                Debug.Fail("Unexpected node tag: " + node.Tag);
                return;
            }

            this.selectedItemName.Text = name;
            this.selectedItemDescription.Text = description;
        }

        void VerifyEnabledStates()
        {
            if (this.SelectedSample == null)
            {
                this.launchButton.Enabled = false;
                //this.csharpButton.Enabled = false;
                //this.vbButton.Enabled = false;
            }
            else
            {
                this.launchButton.Enabled = true;// this.SelectedSample.ExecutableExists;
                //this.csharpButton.Enabled = this.SelectedSample.CsSolutionFileExists;
                //this.vbButton.Enabled = this.SelectedSample.VbSolutionFileExists;
            }
        }

        void VerifyNodeIsInViewAsync(UltraTreeNode node)
        {
            // This works around the fact that sometimes the tree cannot scroll the 
            // node into view because the tree itself is not in view yet.
            ThreadPool.QueueUserWorkItem(delegate
            {
                while (!node.IsInView)
                {
                    node.Control.BeginInvoke(new MethodInvoker(delegate
                    {
                        node.BringIntoView();
                    }));
                    Thread.Sleep(100);
                }
            });
        }

        #endregion // Private Methods

        #region Private Properties

        Sample _selectedSample;
        Sample SelectedSample
        {
            get { return _selectedSample; }
            set
            {
                if (value == _selectedSample)
                    return;

                _selectedSample = value;

                this.VerifyEnabledStates();
            }
        }

        #endregion // Private Properties

        #region NodeToolTipItemCreationFilter [nested class]

        /// <summary>
        /// This is a creation filter that displays a sample's description in a tooltip 
        /// for the node which represents the sample.
        /// </summary>
        private class NodeToolTipItemCreationFilter : IUIElementCreationFilter, IToolTipItem
        {
            #region IToolTipItem Members

            public ToolTipInfo GetToolTipInfo(
                Point mousePosition,
                UIElement element,
                UIElement previousToolTipElement,
                ToolTipInfo toolTipInfoDefault)
            {
                string text = null;

                NodeSelectableAreaUIElement elem = element as NodeSelectableAreaUIElement;
                if (elem != null && elem.Node.Parent != null)
                    text = FeatureBrowser.Properties.Resources.ToolTip_DoubleClickToRunSample;

                if (element is ImageUIElement)
                    text = FeatureBrowser.Properties.Resources.ToolTip_NewSample;

                ToolTipInfo info = new ToolTipInfo(mousePosition);
                info.ToolTipText = text;
                info.MaxWidth = 300;
                return info;
            }

            #endregion

            #region IUIElementCreationFilter Members

            public bool BeforeCreateChildElements(UIElement parent)
            {
                return false;
            }

            public void AfterCreateChildElements(UIElement parent)
            {
                NodeSelectableAreaUIElement elem = parent as NodeSelectableAreaUIElement;
                if (elem != null)
                    elem.ToolTipItem = this;

                ImageUIElement imgElem = parent as ImageUIElement;
                if (imgElem != null)
                    imgElem.ToolTipItem = this;
            }

            #endregion
        }

        #endregion // NodeToolTipItemCreationFilter [nested class]

        static public MainForm  ShowMain()
        {
            //Load the IG isl File
            Infragistics.StyleLibrary.GetStyleLibrary style = new Infragistics.StyleLibrary.GetStyleLibrary();
            //string islFile = style.GetIsl();
            //Infragistics.Win.AppStyling.StyleManager.Load(islFile,true,"IG");
            string islFile = @"Styles\IG.isl";
            Infragistics.Win.AppStyling.StyleManager.Load(islFile,true);
            
            //string islFile = style.GetIsl();
            //Dim foldPath As String = "Styles\"
            //Infragistics.Win.AppStyling.StyleManager.Load(islFile, true);


            FeatureBrowser.UI.MainForm mainForm = null;
            try
            {
                //Application.EnableVisualStyles();
                //Application.SetCompatibleTextRenderingDefault(false);

                // Create the main window and attach a controller to it.
                mainForm = new FeatureBrowser.UI.MainForm();
                FeatureBrowser.Interaction.FeatureBrowserController.AttachToView(mainForm);

                // Apply an application style.
                //const string APPSTYLIST_RESOURCEFILE = "FeatureBrowser.Resources.AppStyle.isl";
                //using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(APPSTYLIST_RESOURCEFILE))
                //    StyleManager.Load(stream, true);

                //Application.Run(mainForm);
            }
            catch (Exception ex)
            {
                string aa = ex.Message;

            }
            return mainForm;
        }


        private void ultraToolbarsManager1_ToolClick_1(object sender, Infragistics.Win.UltraWinToolbars.ToolClickEventArgs e)
        {
            string appCode = "";
            switch (e.Tool.Key)
            {
                case "mnuPrePage":
                    appCode = "PrePage";
                    break;
                case "mnuLogOut":
                    appCode = "LogOut";
                    break;
                case "mnuExit":
                    appCode = "Exit";
                    break;
            }
            Sample sample = new Sample(0, "", 0, "", "", false, false, "", "", new SubCategory(0,"",0,"",false), appCode);
            this.OpenAppCode(this, new OpenAppCodeEventArgs(sample, OpenSampleAs.AppCode));
        }

        private void mnuPrePage_Click(object sender, EventArgs e)
        {
            /*
            string appCode = "";
            appCode = "PrePage";
            Sample sample = new Sample(0, "", 0, "", "", false, false, "", "", new SubCategory(0, "", 0, "", false), appCode);
            this.OpenAppCode(this, new OpenAppCodeEventArgs(sample, OpenSampleAs.AppCode));
             */
            this.Close();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            string appCode = "";
            appCode = "LogOut";
            Sample sample = new Sample(0, "", 0, "", "", false, false, "", "", new SubCategory(0, "", 0, "", false), appCode);
            this.OpenAppCode(this, new OpenAppCodeEventArgs(sample, OpenSampleAs.AppCode));
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Sample sample = new Sample(0, "", 0, "", "", false, false, "", "", new SubCategory(0, "", 0, "", false),"PrePage");
            this.OpenAppCode(this, new OpenAppCodeEventArgs(sample, OpenSampleAs.AppCode));
            e.Cancel = true;
        }

              
    }
}