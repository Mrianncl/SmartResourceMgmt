using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartResourceMgmt.Services;
using System.Windows.Forms.DataVisualization.Charting;
using SmartResourceMgmt.Helpers;

namespace SmartResourceMgmt
{
    public partial class frmMonthlyReport : Form
    {
        private readonly int _currentUserId; //class fields  user id needed so we pass it sa monthly report form and save it 
        private readonly ReportService _reportService; //the refernce basically
        public frmMonthlyReport(int _currentUserId)
        {
            InitializeComponent();
            var dbHelper = new AccessDbHelper(); // creates and preoare the conection
            _reportService = new ReportService(dbHelper); //we used the db helper to pass param sa rpeort service object

            LoadMonthYear();
        }


        /// <summary>
        /// populate the month and year combo boxes with selectable values
        /// months: 1-12, years: current year and previous 5 years
        /// </summary>
        private void LoadMonthYear() //method 1 for the user to select
        {
            // Months
            cmbMonth.Items.AddRange(new string[]
            {
                "1","2","3","4","5","6","7","8","9","10","11","12"  //we manually added 
            });

            // Years (last 5 + current)
            int currentYear = DateTime.Now.Year; //it gets the current 
            for (int y = currentYear - 5; y <= currentYear; y++) //last 5 yrs + currrnt yr to the combo bo
                cmbYear.Items.Add(y);

            cmbMonth.SelectedIndex = 0;
            cmbYear.SelectedIndex = cmbYear.Items.Count - 1;
        }
        

        private void frmMonthlyReport_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }


        /// <summary>
        /// retrieve monthly resource usage from the database for the selected month and year
        /// uses report service to return a datatable and binds it to datagridview
        /// </summary>
        private void btnGenerateReport_Click(object sender, EventArgs e) //method
        {
            if (cmbMonth.SelectedIndex == -1 || cmbYear.SelectedIndex == -1) //checks if a month and year have been selected
            {
                MessageBox.Show("Please select month and year.");
                return;
            }

            int month = int.Parse(cmbMonth.SelectedItem.ToString()); //gets selected 
            int year = int.Parse(cmbYear.SelectedItem.ToString()); 

            // Get report from service
            DataTable dt = _reportService.GetMonthlyReport(month, year); //ask the service report 
            dgvReport.DataSource = dt; //this is the data grid view
            LoadChart(dt);//dt is the dt from report service and loads it on the screen
        }



        /// <summary>
        /// create a column chart based on the datatable from generate report
        /// series: usage per department per resource type
        /// </summary>
        private void LoadChart(DataTable dt) //method
        {
            chartReport.Series.Clear();
            chartReport.Titles.Clear();

            chartReport.Titles.Add("Monthly Resource Usage");

            Series series = new Series("Usage");
            series.ChartType = SeriesChartType.Column;

            foreach (DataRow row in dt.Rows)
            {
                string label = row["Department"].ToString() + " - " + row["ResourceType"].ToString();
                double value = 0;
                double.TryParse(row["TotalUsage"].ToString(), out value);
                series.Points.AddXY(label, value);
            }

            chartReport.Series.Add(series);
        }


        /// <summary>
        /// export the current datagridview content to a csv file
        /// writes headers first, then loops through each row and column
        /// </summary>
        private void btnExport_Click(object sender, EventArgs e) //method this is the CSV handling part
        {
            if (dgvReport.Rows.Count == 0) //checking first the dvgreport or the data grid view
            {
                MessageBox.Show("No data to export.");  //invalid message to stop method
                return;
            }
            using (SaveFileDialog sfd = new SaveFileDialog() //where to save csv thats why wecreated an object
            {
                Filter = "CSV File|*.csv",
                FileName = "MonthlyReport.csv"
            })
            {       //if cancel this is skipped if ok continue to write on CSV file
                if (sfd.ShowDialog() == DialogResult.OK) //here we access its properties and methods
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        // header and 
                        for (int i = 0; i < dgvReport.Columns.Count; i++) //it loops through all columns sa datgridview
                        {
                            sw.Write(dgvReport.Columns[i].HeaderText); //this si the header text depends if name date etc
                            if (i < dgvReport.Columns.Count - 1) sw.Write(","); //trailing comma in CSV
                        }
                        sw.WriteLine(); 

                        // rows
                        foreach (DataGridViewRow row in dgvReport.Rows) //
                        {
                            if (row.IsNewRow) continue; 

                            for (int i = 0; i < dgvReport.Columns.Count; i++) //this is the inner lop  that loops thru all columns in the current row
                            {
                                sw.Write(row.Cells[i].Value?.ToString()); //cell, value and conversion even if null
                                if (i < dgvReport.Columns.Count - 1) sw.Write(","); //same trailing comma for CSV
                            }
                            sw.WriteLine();
                        }
                    }

                    MessageBox.Show("Report exported successfully!");
                }
            }
        }

        private void chartReport_Click(object sender, EventArgs e)
        {

        }

        private void btnGoBack_Click(object sender, EventArgs e) //method
        {
            frmResourceLogs resourcelogsForm = new frmResourceLogs(_currentUserId);
            resourcelogsForm.Show();
            this.Hide();
        }
    }
}
