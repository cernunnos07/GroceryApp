using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using GroceryListEdrick.Models;

namespace GroceryListEdrick
{
    public partial class Form2 : Form
    {
        private GroceryDbContext db;
        private int selectedProductId = 0;

        public Form2()
        {
            InitializeComponent();
            db = new GroceryDbContext();
            LoadCategories();
            LoadGroceryItems();
        }

        private void LoadCategories()
        {
            var categories = db.CategoryT.ToList();
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryId";
            cmbCategory.DataSource = categories;
            cmbCategory.SelectedIndex = -1;
        }

        private void LoadGroceryItems()
        {
            var groceries = db.GroceryItemT
                .Join(db.CategoryT,
                    g => g.CategoryId,
                    c => c.CategoryId,
                    (g, c) => new
                    {
                        g.ProductId,
                        Product = g.ProdName,
                        g.Price,
                        Category = c.CategoryName
                    })
                .ToList();

            dgvGroceries.DataSource = groceries;

            if (dgvGroceries.Columns["ProductId"] != null)
                dgvGroceries.Columns["ProductId"].Visible = false;

            dgvGroceries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGroceries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void dgvGroceries_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvGroceries.Rows[e.RowIndex];
                selectedProductId = Convert.ToInt32(row.Cells["ProductId"].Value);

                var item = db.GroceryItemT.Find(selectedProductId);
                if (item != null)
                {
                    txtProductName.Text = item.ProdName;
                    txtPrice.Text = item.Price.ToString("0.00");
                    cmbCategory.SelectedValue = item.CategoryId;

                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    btnAdd.Enabled = false;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                var newItem = new GroceryItem
                {
                    ProdName = txtProductName.Text.Trim(),
                    Price = decimal.Parse(txtPrice.Text),
                    CategoryId = (int)cmbCategory.SelectedValue
                };

                db.GroceryItemT.Add(newItem);
                db.SaveChanges();

                MessageBox.Show("Item added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadGroceryItems();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId > 0 && ValidateInputs())
            {
                var item = db.GroceryItemT.Find(selectedProductId);
                if (item != null)
                {
                    item.ProdName = txtProductName.Text.Trim();
                    item.Price = decimal.Parse(txtPrice.Text);
                    item.CategoryId = (int)cmbCategory.SelectedValue;

                    db.Entry(item).State = EntityState.Modified;
                    db.SaveChanges();

                    MessageBox.Show("Item updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                    LoadGroceryItems();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId > 0)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this item?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    var item = db.GroceryItemT.Find(selectedProductId);
                    if (item != null)
                    {
                        db.GroceryItemT.Remove(item);
                        db.SaveChanges();

                        MessageBox.Show("Item deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearForm();
                        LoadGroceryItems();
                    }
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadGroceryItems();
            ClearForm();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter product name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price (positive number).", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Please select a category.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtProductName.Clear();
            txtPrice.Clear();
            cmbCategory.SelectedIndex = -1;
            selectedProductId = 0;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = true;
            txtProductName.Focus();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}