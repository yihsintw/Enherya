using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Text;
using FeatureBrowser.Domain;
using System.Configuration;
using System.Data.SqlClient;

 
namespace FeatureBrowser.Data
{
    /// <summary>
    /// Represents the Feature Browser application's local data source.
    /// </summary>
    class Database
    {
        #region Data

        readonly string _connectionString;
        readonly SampleCollection _samples = new SampleCollection(150);

        #endregion // Data

        #region Creation

        static Database _instance;

        /// <summary>
        /// Returns the singleton instance of this class.
        /// </summary>
        public static Database Instance
        {
            [DebuggerStepThrough]
            get { return _instance ?? (_instance = new Database()); }
        }

        private Database()
        {
            //string databaseFilePath = "";// GetVerifiedDatabaseFilePath();
            _connectionString = ConfigurationManager.ConnectionStrings["Clinic.My.MySettings.clinicConnectionString"].ConnectionString; //ConfigurationManager.AppSettings.. "Data Source="192.168.1.77\sqlexpress;Initial Catalog=clinic;Persist Security Info=True;User ID=clinic_user;Password=clinic$user"; //"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + databaseFilePath;
            //_connectionString = ConfigurationManager.ConnectionStrings["FeatureBrowser.Properties.Settings.AppDatabase"].ConnectionString; //ConfigurationManager.AppSettings.. "Data Source="192.168.1.77\sqlexpress;Initial Catalog=clinic;Persist Security Info=True;User ID=clinic_user;Password=clinic$user"; //"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + databaseFilePath;
            //_connectionString = @"Data Source=localhost\sqlexpress;Initial Catalog=clinic_apps;Persist Security Info=True;User ID=clinic_user;Password=clinic$user";
        }

        static string GetVerifiedDatabaseFilePath()
        {
#if DEBUG
            // Make this point to wherever your TFS workspace root is.
            return @"C:\Users\Public\Documents\Infragistics\NetAdvantage 2011.1\Windows Forms\Samples\Data\FeatureBrowser.mdb";
            
#else
            //return @"FeatureBrowser.mdb";

            string databaseFilePath = System.IO.Path.Combine(Program.ApplicationDataFolder, FeatureBrowser.Properties.Settings.Default.DatabaseFileName);

            if (!System.IO.File.Exists(databaseFilePath))
                throw new System.IO.FileNotFoundException(FeatureBrowser.Properties.Resources.ErrorMsg_DatabaseDoesNotExist);

            return databaseFilePath;
#endif
        }

        #endregion // Creation

        #region FetchApplicationData

        //public CategoryCollection FetchApplicationData()
        //{
        //    using (OleDbConnection connection = new OleDbConnection(_connectionString))
        //    {
        //        connection.Open();

        //        CategoryCollection categories = this.FetchCategories(connection);
        //        SubCategoryCollection subcategories = this.FetchSubCategories(connection, categories);
        //        this.FetchSamples(connection, subcategories);

        //        connection.Close();

        //        return categories;
        //    }
        //}

        public CategoryCollection FetchApplicationData()
        {
            using (SqlConnection  connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                CategoryCollection categories = this.FetchCategories(connection);
                SubCategoryCollection subcategories = this.FetchSubCategories(connection, categories);
                this.FetchSamples(connection, subcategories);

                connection.Close();

                return categories;
            }
        }

        #endregion // FetchApplicationData

        #region FindMatchingSamples

        public SampleCollection FindMatchingSamples(string searchTerms)
        {
            using (SqlConnection connection = new SqlConnection (_connectionString))
            {
                connection.Open();
                SampleCollection samples = this.PerformMatchingSamplesQuery(connection, searchTerms);
                connection.Close();

                return samples;
            }
        }

        #endregion // FindMatchingSamples

        #region Private Helpers

        #region FetchCategories

        CategoryCollection FetchCategories(IDbConnection connection)
        {
            CategoryCollection categories = new CategoryCollection();

            IDbCommand cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT ID, DisplayName, VisibleIndex, Description FROM MenuCategories WHERE IsVisible=1 ORDER BY VisibleIndex";
            cmd.CommandType = CommandType.Text;
            using (IDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string displayName = reader.GetString(1);
                    int visibleIndex = reader.GetInt32(2);
                    string description = reader.GetString(3);

                    Category category = new Category(id, displayName, visibleIndex, description);
                    categories.Add(category);
                }
            }

            return categories;
        }

        #endregion // FetchCategories

        #region FetchSubCategories

        SubCategoryCollection FetchSubCategories(IDbConnection connection, CategoryCollection categories)
        {
            SubCategoryCollection subcategories = new SubCategoryCollection(18);

            IDbCommand cmd = connection.CreateCommand();
            cmd.CommandText =
                @"SELECT 
                    ID, ParentID, DisplayName, VisibleIndex, ContainsFeaturedSamples, Description 
                  FROM 
                    MenuSubCategories 
                  WHERE EXISTS(SELECT * FROM MenuCategories WHERE ID = MenuSubCategories.ParentID AND IsVisible = 1)
                  AND IsVisible = 1
                  ORDER BY 
                    ParentID, VisibleIndex";

            cmd.CommandType = CommandType.Text;
            using (IDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    int parentID = reader.GetInt32(1);
                    string displayName = reader.GetString(2);
                    int visibleIndex = reader.GetInt32(3);
                    bool containsFeaturedSamples = reader.GetBoolean(4);
                    string description = reader.GetString(5);

                    SubCategory subcategory = new SubCategory(id, displayName, visibleIndex, description, containsFeaturedSamples);
                    subcategories.Add(subcategory);

                    Category parentCategory = categories.FindByID(parentID);
                    parentCategory.SubCategories.Add(subcategory);
                }
            }

            return subcategories;
        }

        #endregion // FetchSubCategories

        #region FetchSamples

        void FetchSamples(IDbConnection connection, SubCategoryCollection subcategories)
        {
            IDbCommand cmd = connection.CreateCommand();
            cmd.CommandText =
                @"SELECT 
                    ID, ParentID, DisplayName, VisibleIndex, Description, ExeFilePath, IsFeatured, IsNew, CsFilePath, VbFilePath, AppCode
                  FROM 
                    MenuApplications 
                  WHERE IsVisible = 1
                  AND EXISTS(SELECT * FROM MenuSubCategories WHERE ID = MenuApplications.ParentID AND IsVisible = 1)
                  ORDER BY 
                    ParentID, VisibleIndex";

            cmd.CommandType = CommandType.Text;
            using (IDataReader reader = cmd.ExecuteReader())
            {
                SubCategory featuredSamplesSubCategory = subcategories.FindFeaturedSamples();

                while (reader.Read())
                {
                    try
                    {
                        int id = reader.GetInt32(0);
                        int parentID = reader.GetInt32(1);
                        string displayName = reader.GetString(2);
                        int visibleIndex = reader.GetInt32(3);
                        string description = reader.GetString(4);
                        string exeFilePath = (reader.IsDBNull(5)?"":reader.GetString(5));
                        bool isFeatured = reader.GetBoolean(6);
                        bool isNew = reader.GetBoolean(7);
                        string csFilePath = (reader.IsDBNull(8)?"":reader.GetString(8));
                        object vbFilePathObj = reader.GetValue(9);
                        string appCode = string.Empty;
                        appCode = (!reader.IsDBNull(10) ? reader.GetString(10) : "");

                        // Not all samples have a VB.NET version, so this might be null or DBNull.
                        string vbFilePath;
                        if (vbFilePathObj == null || vbFilePathObj is DBNull)
                            vbFilePath = String.Empty;
                        else
                            vbFilePath = vbFilePathObj as string;

                        SubCategory parentSubCategory = subcategories.FindByID(parentID);
                        if (parentSubCategory != null)
                        {
                            Sample sample = new Sample(id, displayName, visibleIndex, description, exeFilePath, isFeatured, isNew, csFilePath, vbFilePath, parentSubCategory, appCode);
                            _samples.Add(sample);


                            parentSubCategory.Samples.Add(sample);

                            if (sample.IsFeatured)
                                featuredSamplesSubCategory.Samples.Add(sample);
                        }
                    }
                    catch (Exception)
                    {

                        throw;
                    }
                }
            }
        }

        #endregion // FetchSamples

        #region PerformMatchingSamplesQuery

        SampleCollection PerformMatchingSamplesQuery(SqlConnection connection, string searchTerms)
        {
            SqlCommand cmd = connection.CreateCommand();
            cmd.CommandType = CommandType.Text;

            // MBS 8/28/09 - 20990
            // If there aren't enough valid terms we shouldn't be blowing up with a DB exception
            //cmd.CommandText = this.BuildSampleSearchQuery(searchTerms);
            string commandText = this.BuildSampleSearchQuery(searchTerms);
            if (commandText != null)
                cmd.CommandText = commandText;
            else
                return null;

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                SampleCollection resultSet = new SampleCollection(8);

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    Sample sample = _samples.FindByID(id);
                    if (sample != null)
                        resultSet.Add(sample);
                }

                return resultSet;
            }
        }

        string BuildSampleSearchQuery(string searchTerms)
        {
            string query =
                @"SELECT 
                    ID
                  FROM 
                    MenuApplications 
                  WHERE
                     {0}
                  ORDER BY 
                    ParentID, DisplayName";

            StringBuilder filter = new StringBuilder();
            List<string> terms = new List<string>(searchTerms.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            terms.RemoveAll(delegate(string term) { return term.Length < 1; });

            // MBS 8/28/09 - 20990
            // If there aren't enough valid terms we shouldn't be blowing up with a DB exception
            if (terms.Count == 0)
                return null;

            for (int i = 0; i < terms.Count; ++i)
            {
				// MD 3/2/10 - TFS28739
				// Remove any square brackets. They are not in the database. We just add them when displaying the 
				// full sample name.
                //filter.AppendFormat(" IIF(ISNULL(KeyWords),' ',KeyWords)+Description+DisplayName LIKE '%{0}%'", terms[i]);
				string term = terms[i];
				term = term.Replace("[", "");
				term = term.Replace("]", "");
                //filter.AppendFormat(" IIF(ISNULL(KeyWords),' ',KeyWords)+Description+DisplayName LIKE '%{0}%'", term);
                filter.AppendFormat(" ISNULL(KeyWords,'') + Description + DisplayName LIKE '%{0}%'", term);

                if (i < terms.Count - 1)
                    filter.Append(" AND");
            }
            
            return String.Format(query, filter.ToString());
        }

        #endregion // PerformMatchingSamplesQuery

        #endregion // Private Helpers
    }
}