using ITI_WF.Context;
using ITI_WF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ITI_WF
{
    public partial class Form1 : Form
    {
        private readonly ITIContext _context;

        // Constructor
        public Form1()
        {
            InitializeComponent();
            _context = new ITIContext(); // Creates a new context
        }

        // Constructor with dependency injection
        public Form1(ITIContext context) : this()
        {
            _context = context;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Populate the TablesList ComboBox with available tables
                List<string> Tables = new List<string>()
                {
                    "Course",
                    "Topics",
                    "Student",
                    "Instructor",
                    "Department"
                };

                TablesList.DataSource = Tables;

                // Optionally select the first item by default
                if (Tables.Count > 0)
                {
                    TablesList.SelectedIndex = 0;
                    // Load data for the first table immediately
                    LoadTableData(TablesList.SelectedItem.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading form: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // This handles the ComboBox selection change - matches your Designer event
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (TablesList.SelectedItem == null) return;

                string selectedTable = TablesList.SelectedItem.ToString();
                LoadTableData(selectedTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTableData(string tableName)
        {
            try
            {
                // Disable any data binding during load
                dataGridView1.DataSource = null;

                switch (tableName)
                {
                    case "Course":
                        var courses = _context.Courses
                            .Select(c => new
                            {
                                c.CrsId,      // Replace with your actual column names
                                c.CrsName,
                                c.CrsDuration,
                                // Add other columns you want
                            })
                            .ToList();
                        dataGridView1.DataSource = courses;
                        break;
                    case "Topics":
                        var toopics = _context.Topics.Select(e => new { e.TopId, e.TopName }).ToList();
                        dataGridView1.DataSource = toopics;
                        break;
                    case "Student":
                        var students = _context.Students.Select(e => new { e.StId, e.StFname, e.Dept.DeptName }).ToList();
                        dataGridView1.DataSource = students;
                        break;
                    case "Instructor":
                        var ints = _context.Instructors.Select(e => new { e.InsId, e.InsName }).ToList();
                        dataGridView1.DataSource = ints;
                        break;
                    case "Department":
                        var deps = _context.Departments.Select(e => new { e.DeptId, e.DeptName, e.DeptManager, e.DeptLocation, e.DeptDesc }).ToList();
                        dataGridView1.DataSource = deps;
                        break;
                    default:
                        dataGridView1.DataSource = null;
                        break;
                }

                // Auto-size columns for better display
                if (dataGridView1.DataSource != null)
                {
                    dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

                    // Set some display properties for better user experience
                    dataGridView1.ReadOnly = true; // Set to false if you want to allow editing
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dataGridView1.MultiSelect = false;
                    dataGridView1.AllowUserToAddRows = false;
                    dataGridView1.AllowUserToDeleteRows = false;

                    // Update form title to show current table
                    this.Text = $"ITI Database - Viewing {tableName}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading {tableName} data: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Handle the OK button click (Refresh functionality) - matches your Designer event
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Refresh the current table's data
                if (TablesList.SelectedItem != null)
                {
                    LoadTableData(TablesList.SelectedItem.ToString());
                    MessageBox.Show("Data refreshed successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Please select a table first.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Optional: Add search/filter functionality
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // You can implement search/filter here if you add a TextBox
        }

        // Dispose the context when the form is closing
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            _context?.Dispose();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            var txt = textBox1.Text;
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            // Check if textbox has value
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a Course ID!");
                return;
            }

            // Parse the string to int safely
            if (int.TryParse(textBox1.Text, out int courseId))
            {
                var CourseRow = _context.Courses
                            .Select(c => new
                            {
                                c.CrsId,      // Replace with your actual column names
                                c.CrsName,
                                c.CrsDuration,
                                // Add other columns you want
                            })
                    .Where(c => c.CrsId == courseId)  // Changed parameter name from 'e' to 'c' to avoid conflict
                    .FirstOrDefault();

                if (CourseRow != null)
                {
                    textBox2.Text = CourseRow.CrsName;
                    textBox3.Text = CourseRow.CrsDuration.ToString();

                    // Show result in DataGridView
                    dataGridView1.DataSource = new List<Object> { CourseRow };
                    MessageBox.Show($"Course found: {CourseRow.CrsName}");
                }
                else
                {
                    MessageBox.Show($"No course found with ID: {courseId}");
                    dataGridView1.DataSource = null;
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid number!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a Course ID!");
                return;
            }

            // Parse the string to int safely
            if (int.TryParse(textBox1.Text, out int courseId))
            {
                var CourseRow = _context.Courses
                    .Where(c => c.CrsId == courseId)  // Changed parameter name from 'e' to 'c' to avoid conflict
                    .FirstOrDefault();

                if (CourseRow != null)
                {
                    _context.Courses.Remove(CourseRow);
                    _context.SaveChanges();
                    // Show result in DataGridView
                    //dataGridView1.DataSource = new List<Course> { CourseRow };
                    MessageBox.Show("Course Deleted");
                }
                else
                {
                    MessageBox.Show($"No course found with ID: {courseId}");
                    dataGridView1.DataSource = null;
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid number!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int courseId))
            {
                var CourseRow = _context.Courses
                    .Where(c => c.CrsId == courseId)
                    .FirstOrDefault();

                CourseRow.CrsName = textBox2.Text;
                CourseRow.CrsDuration = Convert.ToInt32(textBox3.Text);

                _context.SaveChanges();
                MessageBox.Show("Course updated successfully!");
            }

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            var Name = textBox2.Text;
            var Duration = Convert.ToInt32(textBox3.Text);

            _context.Courses.Add(new Course { CrsName = Name, CrsDuration = Duration });
            _context.SaveChanges();
        }

        private void button5_Click(object sender, EventArgs e)
        {
           LoadTableData(TablesList.SelectedItem.ToString());

        }
    }
}