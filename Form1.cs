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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Expenses_Calculation
{
    public partial class Form1 : Form
    {
        private ExpenseManager Manager = new ExpenseManager();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = " ";
            lblTotalPrice.Text = " ";

            listViewExpenes.View = View.Details;

            int totalWidth = listViewExpenes.ClientSize.Width;
            int columnCount = 4;
            int columnWidth = totalWidth / columnCount;

            listViewExpenes.Columns.Add("Item Number", 250);
            listViewExpenes.Columns.Add("ItemName", columnWidth);
            listViewExpenes.Columns.Add("Price", 250);
            listViewExpenes.Columns.Add("Date", columnWidth);

           
            RefreshListView();
        }


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtboxItemName.Text))
            {
                MessageBox.Show("Please, Add Item Name", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                return;
            }

            if (numericUpDown1.Value <= 0)
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            if (dateTimePicker1.CustomFormat == " ")
            {
                MessageBox.Show("Please choose a date.", "Missing Date");
                return;
            }

            Manager.AddExpense(txtboxItemName.Text, numericUpDown1.Value, dateTimePicker1.Value);
            RefreshListView();

            txtboxItemName.Clear();
            numericUpDown1.Value = 0;
            dateTimePicker1.CustomFormat = " ";
        }  
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listViewExpenes.SelectedItems.Count > 0)
            {
                DialogResult Result = MessageBox.Show("Are You Sure To Delete This Item", "Delete Item", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (Result == DialogResult.Yes)
                {
                    int selectedIndex = listViewExpenes.SelectedItems[0].Index;
                    Manager.DeleteExpense(selectedIndex);
                    RefreshListView();
                }
            }
            else
            {
                MessageBox.Show("No Item Found In The List", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void listViewExpenes_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                btnDelete.PerformClick();
            }
        }

        private void btnCalculatePrice_Click(object sender, EventArgs e)
        {
            if (Manager.Expenses.Count <= 0)
            {
                MessageBox.Show("No Items Exist", "Items Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            lblTotalPrice.Text = Manager.CalculateTotal().ToString() + " EGP";
        }
        private void btnSaveToFile_Click(object sender, EventArgs e)
        {
            if (Manager.Expenses.Count <= 0)
            {
                MessageBox.Show("No Items In The List To Save", "Items Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            SaveFileDialog SaveDialog = new SaveFileDialog();
            SaveDialog.Title = "Enter File Name and Save Path";
            SaveDialog.Filter = "Text Files (*.txt) | *.txt";
            SaveDialog.DefaultExt = "txt";
            SaveDialog.FileName = "Expense.txt";

            if (SaveDialog.ShowDialog() == DialogResult.OK)
            {
                Manager.SaveToFile(SaveDialog.FileName);
                MessageBox.Show("File Saved Successfully", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult result =  MessageBox.Show("Are You Sure?","Exit",MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
            }
        }

        private void RefreshListView()
        {
            listViewExpenes.Items.Clear();

            foreach (var exp in Manager.Expenses)
            {
                ListViewItem item = new ListViewItem(exp.ItemNumber.ToString());
                item.SubItems.Add(exp.ItemName);
                item.SubItems.Add(exp.Price.ToString());
                item.SubItems.Add(exp.Date.ToString("dd/MM/yyyy"));
                listViewExpenes.Items.Add(item);
            }
        }



    }
}
