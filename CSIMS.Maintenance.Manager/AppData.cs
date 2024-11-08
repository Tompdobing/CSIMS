using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSIMS.Maintenance.Manager
{
    /// <summary>
    /// Provides methods to manage application data.
    /// </summary>
    public static class AppData
    {
        /// <summary>
        /// Populates the specified <see cref="KryptonDataGridView"/> with version information of all assemblies in the current application domain.
        /// </summary>
        /// <param name="kk">The <see cref="KryptonDataGridView"/> to populate.</param>
        public static void PopulateDataGridWithVersions(KryptonDataGridView kk)
        {
            // Define columns
            kk.Columns.Add("ProjectName", "Project Name");
            kk.Columns.Add("Version", "Version");
            kk.Columns.Add("Date", "Date");

            // Get all assemblies in the current application domain
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach (var assembly in assemblies)
            {
                // Get the version information
                var version = assembly.GetName().Version.ToString();
                var date = System.IO.File.GetLastWriteTime(assembly.Location).ToString("yyyy-MM-dd");

                // Add a row to the DataGridView
                kk.Rows.Add(assembly.GetName().Name, version, date);
            }

            // Set DataGridView properties
            kk.ReadOnly = true;
            kk.AllowUserToAddRows = false;
            kk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            kk.AllowUserToOrderColumns = false;
            kk.AllowUserToResizeColumns = false;
            kk.AllowUserToResizeRows = false;
            kk.Sort(kk.Columns[1], System.ComponentModel.ListSortDirection.Ascending);
        }
    }
}