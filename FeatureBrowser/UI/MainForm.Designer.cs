namespace FeatureBrowser.UI
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            Infragistics.Win.Appearance appearance12 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance1 = new Infragistics.Win.Appearance();
            Infragistics.Win.Appearance appearance16 = new Infragistics.Win.Appearance();
            this.categoryExplorer = new Infragistics.Win.UltraWinExplorerBar.UltraExplorerBar();
            this.searchControlHost = new System.Windows.Forms.Panel();
            this.launchButton = new Infragistics.Win.Misc.UltraButton();
            this.selectedItemDescription = new Infragistics.Win.FormattedLinkLabel.UltraFormattedTextEditor();
            this.selectedItemName = new Infragistics.Win.Misc.UltraLabel();
            this.ugbContainer = new Infragistics.Win.Misc.UltraGroupBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnExit = new Infragistics.Win.Misc.UltraButton();
            this.btnLogOut = new Infragistics.Win.Misc.UltraButton();
            this.mnuPrePage = new Infragistics.Win.Misc.UltraButton();
            ((System.ComponentModel.ISupportInitialize)(this.categoryExplorer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ugbContainer)).BeginInit();
            this.ugbContainer.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // categoryExplorer
            // 
            resources.ApplyResources(this.categoryExplorer, "categoryExplorer");
            this.categoryExplorer.GroupSettings.Style = Infragistics.Win.UltraWinExplorerBar.GroupStyle.ControlContainer;
            this.categoryExplorer.Name = "categoryExplorer";
            this.categoryExplorer.Style = Infragistics.Win.UltraWinExplorerBar.UltraExplorerBarStyle.Listbar;
            this.categoryExplorer.SelectedGroupChanged += new Infragistics.Win.UltraWinExplorerBar.SelectedGroupChangedEventHandler(this.categoryExplorer_SelectedGroupChanged);
            // 
            // searchControlHost
            // 
            this.searchControlHost.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.searchControlHost, "searchControlHost");
            this.searchControlHost.Name = "searchControlHost";
            // 
            // launchButton
            // 
            appearance12.Image = ((object)(resources.GetObject("appearance12.Image")));
            resources.ApplyResources(appearance12.FontData, "appearance12.FontData");
            resources.ApplyResources(appearance12, "appearance12");
            appearance12.ForceApplyResources = "FontData|";
            this.launchButton.Appearance = appearance12;
            resources.ApplyResources(this.launchButton, "launchButton");
            this.launchButton.Name = "launchButton";
            this.launchButton.StyleSetName = "navButton";
            this.launchButton.Click += new System.EventHandler(this.launchButton_Click);
            // 
            // selectedItemDescription
            // 
            resources.ApplyResources(appearance1.FontData, "appearance1.FontData");
            resources.ApplyResources(appearance1, "appearance1");
            appearance1.ForceApplyResources = "FontData|";
            this.selectedItemDescription.Appearance = appearance1;
            resources.ApplyResources(this.selectedItemDescription, "selectedItemDescription");
            this.selectedItemDescription.Name = "selectedItemDescription";
            this.selectedItemDescription.ReadOnly = true;
            // 
            // selectedItemName
            // 
            resources.ApplyResources(appearance16, "appearance16");
            resources.ApplyResources(appearance16.FontData, "appearance16.FontData");
            appearance16.ForceApplyResources = "|FontData";
            this.selectedItemName.Appearance = appearance16;
            resources.ApplyResources(this.selectedItemName, "selectedItemName");
            this.selectedItemName.Name = "selectedItemName";
            this.selectedItemName.StyleSetName = "sampleTitle";
            // 
            // ugbContainer
            // 
            this.ugbContainer.Controls.Add(this.panel2);
            this.ugbContainer.Controls.Add(this.searchControlHost);
            this.ugbContainer.Controls.Add(this.selectedItemDescription);
            this.ugbContainer.Controls.Add(this.selectedItemName);
            this.ugbContainer.Controls.Add(this.panel1);
            resources.ApplyResources(this.ugbContainer, "ugbContainer");
            this.ugbContainer.Name = "ugbContainer";
            this.ugbContainer.StyleSetName = "gbHeader";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.launchButton);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnExit);
            this.panel1.Controls.Add(this.btnLogOut);
            this.panel1.Controls.Add(this.mnuPrePage);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // btnExit
            // 
            resources.ApplyResources(this.btnExit, "btnExit");
            this.btnExit.Name = "btnExit";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnLogOut
            // 
            resources.ApplyResources(this.btnLogOut, "btnLogOut");
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // mnuPrePage
            // 
            resources.ApplyResources(this.mnuPrePage, "mnuPrePage");
            this.mnuPrePage.Name = "mnuPrePage";
            this.mnuPrePage.Click += new System.EventHandler(this.mnuPrePage_Click);
            // 
            // MainForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.categoryExplorer);
            this.Controls.Add(this.ugbContainer);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.categoryExplorer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ugbContainer)).EndInit();
            this.ugbContainer.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

	   private Infragistics.Win.UltraWinExplorerBar.UltraExplorerBar categoryExplorer;
       private Infragistics.Win.Misc.UltraLabel selectedItemName;
       private Infragistics.Win.FormattedLinkLabel.UltraFormattedTextEditor selectedItemDescription;
        private Infragistics.Win.Misc.UltraButton launchButton;
        private System.Windows.Forms.Panel searchControlHost;
        private Infragistics.Win.Misc.UltraGroupBox ugbContainer;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private Infragistics.Win.Misc.UltraButton mnuPrePage;
        private Infragistics.Win.Misc.UltraButton btnExit;
        private Infragistics.Win.Misc.UltraButton btnLogOut;

    }
}