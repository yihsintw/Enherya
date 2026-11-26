using System;
using System.Drawing;
using System.Windows.Forms;
using FeatureBrowser.Domain;
using Infragistics.Win.UltraWinGrid;

namespace FeatureBrowser.UI
{
    /// <summary>
    /// Provides an interface with which the user can search for samples
    /// by providing search terms, and select a sample with a single click
    /// of the mouse or by pressing the Enter key.
    /// </summary>
    public partial class SampleSearchControl : UserControl
    {
        #region Data

        bool _wasNavigationTriggeredByEnterKey;

        #endregion // Data

        #region Constructor

        public SampleSearchControl()
        {
            InitializeComponent();

            this.searchLabel.Text = FeatureBrowser.Properties.Resources.SearchLabel_DisplayText;
            
            this.Load += delegate
            {
                this.searchCombo.DropDownWidth = this.searchCombo.Width;
            };
        }

        #endregion // Constructor

        #region Events

        /// <summary>
        /// Raised when the user wants to navigate to a sample.
        /// </summary>
        public event EventHandler<SampleSelectedEventArgs> SampleSelected;

        protected virtual void OnSampleSelected(SampleSelectedEventArgs args)
        {
            if (this.SampleSelected != null)
                this.SampleSelected(this, args);
        }

        /// <summary>
        /// Raised when the search control needs to display a list of samples that relate to the input text.
        /// </summary>
        public event EventHandler<RequestMatchingSamplesEventArgs> RequestMatchingSamples;

        protected virtual void OnRequestMatchingSamples(RequestMatchingSamplesEventArgs args)
        {
            if (this.RequestMatchingSamples != null)
                this.RequestMatchingSamples(this, args);
        }

        #endregion // Events

        #region Event Handling Methods

        void clearSearchButton_Click(object sender, EventArgs e)
        {
            this.searchCombo.Text = null;
        }

        void searchCombo_AfterCloseUp(object sender, EventArgs e)
        {
            try
            {
                if (!_wasNavigationTriggeredByEnterKey)
                {
                    // Oh my, this is one terribly ugly hack.  Life goes on.
                    // This code determines if the mouse cursor was over the dropdown
                    // when it was still open.  If not, then the user must have clicked
                    // somewhere else on the Form to cause the dropdown to close.  Note,
                    // if the user navigated to a sample via the Enter key, we don't care
                    // where the mouse cursor is at the moment.
                    const int SEARCH_COMBO_HEIGHT = 200;
                    Point pt = this.searchCombo.PointToClient(Control.MousePosition);
                    bool mouseCursorWasOverCombo =
                        -1 < pt.X &&
                        -1 < pt.Y &&
                        pt.X < this.searchCombo.Width &&
                        pt.Y < SEARCH_COMBO_HEIGHT;

                    if (!mouseCursorWasOverCombo)
                        return;
                }

                if (this.searchCombo.SelectedRow != null)
                {
                    Sample selectedSample = this.searchCombo.SelectedRow.ListObject as Sample;
                    this.OnSampleSelected(new SampleSelectedEventArgs(selectedSample));
                }
            }
            finally
            {
                _wasNavigationTriggeredByEnterKey = false;
                this.searchCombo.Text = null;
            }
        }

        void searchCombo_InitializeLayout(object sender, InitializeLayoutEventArgs e)
        {
            e.Layout.Bands[0].ColHeadersVisible = false;

            foreach (UltraGridColumn column in e.Layout.Bands[0].Columns)
            {
                if (column.Header.Caption == this.searchCombo.DisplayMember)
                {
                    column.Width = this.searchCombo.DropDownWidth - SystemInformation.VerticalScrollBarWidth - 2;
                }
                else
                {
                    column.Hidden = true;
                }
            }
        }

        void searchCombo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _wasNavigationTriggeredByEnterKey = true;

                if (this.searchCombo.IsDroppedDown && this.searchCombo.SelectedRow != null)
                    this.searchCombo.PerformAction(UltraComboAction.CloseDropdown);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.searchCombo.Text = String.Empty;
            }
        }

        void searchCombo_TextChanged(object sender, EventArgs e)
        {
            // If the user is navigating through the list of samples via the arrow keys,
            // ignore changes to the control's Text.  This is necessary because the text
            // automatically changes to the selected row's display text.
            if (this.searchCombo.SelectedRow != null)
                return;

            int selectionStart = this.searchCombo.Textbox.SelectionStart;

            string searchTerms = (this.searchCombo.Text ?? String.Empty).Trim();
            bool shouldSearch = searchTerms.Length > 0;
            bool successfulSearch = shouldSearch && this.SearchForMatchingSamples(searchTerms);

            if (!successfulSearch)
                this.searchCombo.DataSource = null;

            // Opening/closing the dropdown and assigning a new DataSource causes
            // the text selection and caret location to change.  This code sets
            // it back a reasonable setting.
            this.searchCombo.Textbox.SelectionLength = 0;
            this.searchCombo.Textbox.SelectionStart = selectionStart;
        }

        #endregion // Event Handling Methods

        #region Private Helpers

        bool SearchForMatchingSamples(string searchTerms)
        {
            RequestMatchingSamplesEventArgs args = new RequestMatchingSamplesEventArgs(searchTerms);
            this.OnRequestMatchingSamples(args);

            bool foundMatchingSamples = args.MatchingSamples != null && 0 < args.MatchingSamples.Count;

            if (foundMatchingSamples)
            {
                this.searchCombo.DataSource = args.MatchingSamples;

                if (!searchCombo.IsDroppedDown)
                    this.searchCombo.PerformAction(UltraComboAction.Dropdown);
            }
            
            return foundMatchingSamples;
        }

        #endregion // Private Helpers
    }
}