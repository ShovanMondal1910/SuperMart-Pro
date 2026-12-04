using SuperMart_Pro.Controllers;
using SuperMart_Pro.IDGenarator;
using SuperMart_Pro.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SuperMart_Pro.View.Product
{
    public partial class CategoryBrandManagerGUI : Form
    {
        private List<Category> _categories = new();
        private List<Brand> _brands = new();
        private Category? _editingCategory;
        private Brand? _editingBrand;

        private sealed class ParentCategoryItem
        {
            public string CategoryID { get; init; } = string.Empty;
            public string DisplayText { get; init; } = string.Empty;
            public override string ToString() => DisplayText;
        }

        public CategoryBrandManagerGUI(int initialTabIndex = 0)
        {
            InitializeComponent();
            AttachMouseWheelGuards();

            if (initialTabIndex == 1)
                mainTabControl.SelectedIndex = 1;

            Load += CategoryBrandManagerGUI_Load;
            CloseFormbutton.Click += (_, _) => Close();

            CatSearchtextBox.TextChanged += (_, _) => LoadCategories();
            CatClearSearchbutton.Click += (_, _) => { CatSearchtextBox.Clear(); CatSearchtextBox.Focus(); };
            CatActiveOnlycheckBox.CheckedChanged += (_, _) => LoadCategories();
            CategoryDataGridView.SelectionChanged += CategoryDataGridView_SelectionChanged;
            CatNewbutton.Click += (_, _) => { PrepareNewCategory(); CategoryNametextBox.Focus(); };
            GenerateCatIDbutton.Click += (_, _) => CategoryIDtextBox.Text = CategoryIDGenarator.GenerateCategoryID();
            SaveCategorybutton.Click += SaveCategorybutton_Click;
            DeleteCategorybutton.Click += DeleteCategorybutton_Click;
            ClearCategorybutton.Click += (_, _) => PrepareNewCategory();

            BrandSearchtextBox.TextChanged += (_, _) => LoadBrands();
            BrandClearSearchbutton.Click += (_, _) => { BrandSearchtextBox.Clear(); BrandSearchtextBox.Focus(); };
            BrandActiveOnlycheckBox.CheckedChanged += (_, _) => LoadBrands();
            BrandDataGridView.SelectionChanged += BrandDataGridView_SelectionChanged;
            BrandNewbutton.Click += (_, _) => { PrepareNewBrand(); BrandNametextBox.Focus(); };
            GenerateBrandIDbutton.Click += (_, _) => BrandIDtextBox.Text = BrandIDGenarator.GenerateBrandID();
            BrowseLogobutton.Click += BrowseLogobutton_Click;
            ClearLogobutton.Click += (_, _) => ClearBrandLogo();
            SaveBrandbutton.Click += SaveBrandbutton_Click;
            DeleteBrandbutton.Click += DeleteBrandbutton_Click;
            ClearBrandbutton.Click += (_, _) => PrepareNewBrand();
        }

        private void AttachMouseWheelGuards()
        {
            foreach (Control ctrl in new Control[]
            {
                ParentCategorycomboBox,
                DefaultVatnumericUpDown,
                DefaultStoragecomboBox,
                DefaultReturnWindownumericUpDown,
                DisplayOrdernumericUpDown
            })
            {
                ctrl.MouseWheel += (_, e) =>
                {
                    if (ctrl is ComboBox cb && cb.DroppedDown) return;
                    if (e is HandledMouseEventArgs h) h.Handled = true;
                };
            }
        }

        private void CategoryBrandManagerGUI_Load(object? sender, EventArgs e)
        {
            CategoryController.EnsureTableCreated();
            BrandController.EnsureTableCreated();
            LoadCategories();
            LoadBrands();
            PrepareNewCategory();
            PrepareNewBrand();
        }

        private void LoadCategories(string? reselectCategoryID = null)
        {
            string kw = CatSearchtextBox.Text.Trim();
            _categories = string.IsNullOrWhiteSpace(kw)
                ? CategoryController.GetAllCategories(CatActiveOnlycheckBox.Checked)
                : CategoryController.SearchCategories(kw, CatActiveOnlycheckBox.Checked);

            CategoryDataGridView.AutoGenerateColumns = false;
            CategoryDataGridView.DataSource = null;
            CategoryDataGridView.DataSource = _categories;

            int activeCount = _categories.Count(c => c.IsActive);
            CatSummarylabel.Text = $"{_categories.Count} category record(s) ({activeCount} active).";

            if (!string.IsNullOrWhiteSpace(reselectCategoryID) && _categories.Count > 0)
            {
                int idx = _categories.FindIndex(c => string.Equals(c.CategoryID, reselectCategoryID, StringComparison.OrdinalIgnoreCase));
                if (idx >= 0 && idx < CategoryDataGridView.Rows.Count)
                {
                    CategoryDataGridView.ClearSelection();
                    CategoryDataGridView.Rows[idx].Selected = true;
                    CategoryDataGridView.CurrentCell = CategoryDataGridView.Rows[idx].Cells[0];
                }
            }

            LoadParentCategoryOptions(_editingCategory?.CategoryID);
        }

        private void LoadParentCategoryOptions(string? excludeId = null)
        {
            List<Category> all = CategoryController.GetAllCategories();
            var items = new List<ParentCategoryItem>
            {
                new ParentCategoryItem { CategoryID = string.Empty, DisplayText = "(Top-Level Root Category)" }
            };

            foreach (Category cat in all)
            {
                if (!string.IsNullOrWhiteSpace(excludeId) && string.Equals(cat.CategoryID, excludeId, StringComparison.OrdinalIgnoreCase))
                    continue;
                items.Add(new ParentCategoryItem { CategoryID = cat.CategoryID, DisplayText = $"{cat.CategoryName} ({cat.CategoryID})" });
            }

            string? currentParent = (ParentCategorycomboBox.SelectedItem as ParentCategoryItem)?.CategoryID;
            ParentCategorycomboBox.DataSource = null;
            ParentCategorycomboBox.DataSource = items;
            int idx = string.IsNullOrWhiteSpace(currentParent)
                ? 0
                : items.FindIndex(i => string.Equals(i.CategoryID, currentParent, StringComparison.OrdinalIgnoreCase));
            ParentCategorycomboBox.SelectedIndex = idx >= 0 ? idx : 0;
        }

        private void CategoryDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (CategoryDataGridView.CurrentRow?.DataBoundItem is not Category cat)
                return;

            _editingCategory = cat;
            catFormGroup.Text = $"Editing Category: {cat.CategoryName} ({cat.CategoryID})";
            CategoryIDtextBox.Text = cat.CategoryID;
            CategoryIDtextBox.ReadOnly = true;
            GenerateCatIDbutton.Enabled = false;
            CategoryCodetextBox.Text = cat.CategoryCode;
            CategoryNametextBox.Text = cat.CategoryName;
            LoadParentCategoryOptions(cat.CategoryID);

            if (ParentCategorycomboBox.DataSource is List<ParentCategoryItem> items)
            {
                int idx = items.FindIndex(i => string.Equals(i.CategoryID, cat.ParentCategoryID, StringComparison.OrdinalIgnoreCase));
                ParentCategorycomboBox.SelectedIndex = idx >= 0 ? idx : 0;
            }

            DefaultVatnumericUpDown.Value = Math.Clamp(cat.DefaultVatPercent, 0m, 100m);
            DefaultStoragecomboBox.SelectedItem = DefaultStoragecomboBox.Items.Cast<string>()
                .FirstOrDefault(s => string.Equals(s, cat.DefaultStorageType, StringComparison.OrdinalIgnoreCase)) ?? "Ambient";
            DefaultReturnWindownumericUpDown.Value = Math.Clamp(cat.DefaultReturnWindowDays, 0, 365);
            DisplayOrdernumericUpDown.Value = Math.Clamp(cat.DisplayOrder, 0, 10000);
            DefaultTrackExpirycheckBox.Checked = cat.DefaultTrackExpiry;
            DefaultAllowReturncheckBox.Checked = cat.DefaultAllowReturn;
            CatIsActivecheckBox.Checked = cat.IsActive;
            CatDescriptiontextBox.Text = cat.Description;
            DeleteCategorybutton.Enabled = true;
        }

        private void PrepareNewCategory()
        {
            _editingCategory = null;
            CategoryDataGridView.ClearSelection();
            catFormGroup.Text = "Category Details (New Category)";
            CategoryIDtextBox.ReadOnly = false;
            GenerateCatIDbutton.Enabled = true;
            CategoryIDtextBox.Text = CategoryIDGenarator.GenerateCategoryID();
            CategoryCodetextBox.Clear();
            CategoryNametextBox.Clear();
            LoadParentCategoryOptions();
            if (ParentCategorycomboBox.Items.Count > 0) ParentCategorycomboBox.SelectedIndex = 0;
            DefaultVatnumericUpDown.Value = 0m;
            DefaultStoragecomboBox.SelectedItem = "Ambient";
            DefaultReturnWindownumericUpDown.Value = 7;
            DisplayOrdernumericUpDown.Value = 0;
            DefaultTrackExpirycheckBox.Checked = false;
            DefaultAllowReturncheckBox.Checked = true;
            CatIsActivecheckBox.Checked = true;
            CatDescriptiontextBox.Clear();
            DeleteCategorybutton.Enabled = false;
        }

        private void SaveCategorybutton_Click(object? sender, EventArgs e)
        {
            var model = new Category(
                categoryID: CategoryIDtextBox.Text.Trim().ToUpperInvariant(),
                categoryName: CategoryNametextBox.Text.Trim(),
                categoryCode: CategoryCodetextBox.Text.Trim().ToUpperInvariant(),
                parentCategoryID: (ParentCategorycomboBox.SelectedItem as ParentCategoryItem)?.CategoryID ?? string.Empty,
                defaultVatPercent: DefaultVatnumericUpDown.Value,
                defaultStorageType: DefaultStoragecomboBox.SelectedItem?.ToString() ?? "Ambient",
                defaultTrackExpiry: DefaultTrackExpirycheckBox.Checked,
                defaultAllowReturn: DefaultAllowReturncheckBox.Checked,
                defaultReturnWindowDays: (int)DefaultReturnWindownumericUpDown.Value,
                displayOrder: (int)DisplayOrdernumericUpDown.Value,
                description: CatDescriptiontextBox.Text.Trim(),
                isActive: CatIsActivecheckBox.Checked,
                createdBy: "System",
                updatedBy: "System");

            bool ok = _editingCategory == null
                ? CategoryController.AddCategory(model, out string err)
                : CategoryController.UpdateCategory(model, out err);

            if (!ok)
            {
                MessageBox.Show(err, "Category Validation / DB Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Category '{model.CategoryName}' saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadCategories(model.CategoryID);
        }

        private void DeleteCategorybutton_Click(object? sender, EventArgs e)
        {
            if (_editingCategory == null) return;
            if (MessageBox.Show($"Delete Category '{_editingCategory.CategoryName}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (!CategoryController.DeleteCategory(_editingCategory.CategoryID, out string err))
            {
                MessageBox.Show(err, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadCategories();
            PrepareNewCategory();
        }

        private void LoadBrands(string? reselectBrandID = null)
        {
            string kw = BrandSearchtextBox.Text.Trim();
            List<Brand> all = BrandController.GetAllBrands(BrandActiveOnlycheckBox.Checked);
            _brands = string.IsNullOrWhiteSpace(kw)
                ? all
                : all.Where(b => b.BrandID.Contains(kw, StringComparison.OrdinalIgnoreCase)
                              || b.BrandName.Contains(kw, StringComparison.OrdinalIgnoreCase)
                              || b.BrandCode.Contains(kw, StringComparison.OrdinalIgnoreCase)
                              || b.ManufacturerName.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            BrandDataGridView.AutoGenerateColumns = false;
            BrandDataGridView.DataSource = null;
            BrandDataGridView.DataSource = _brands;

            int activeCount = _brands.Count(b => b.IsActive);
            BrandSummarylabel.Text = $"{_brands.Count} brand record(s) ({activeCount} active).";

            if (!string.IsNullOrWhiteSpace(reselectBrandID) && _brands.Count > 0)
            {
                int idx = _brands.FindIndex(b => string.Equals(b.BrandID, reselectBrandID, StringComparison.OrdinalIgnoreCase));
                if (idx >= 0 && idx < BrandDataGridView.Rows.Count)
                {
                    BrandDataGridView.ClearSelection();
                    BrandDataGridView.Rows[idx].Selected = true;
                    BrandDataGridView.CurrentCell = BrandDataGridView.Rows[idx].Cells[0];
                }
            }
        }

        private void BrandDataGridView_SelectionChanged(object? sender, EventArgs e)
        {
            if (BrandDataGridView.CurrentRow?.DataBoundItem is not Brand brand)
                return;

            _editingBrand = brand;
            brandFormGroup.Text = $"Editing Brand: {brand.BrandName} ({brand.BrandID})";
            BrandIDtextBox.Text = brand.BrandID;
            BrandIDtextBox.ReadOnly = true;
            GenerateBrandIDbutton.Enabled = false;
            BrandCodetextBox.Text = brand.BrandCode;
            BrandNametextBox.Text = brand.BrandName;
            ManufacturertextBox.Text = brand.ManufacturerName;
            CountrytextBox.Text = brand.CountryOfOrigin;
            WebsitetextBox.Text = brand.Website;
            BrandIsActivecheckBox.Checked = brand.IsActive;
            BrandDescriptiontextBox.Text = brand.Description;

            ClearBrandLogo();
            if (brand.Logo != null && brand.Logo.Length > 0)
            {
                using var ms = new MemoryStream(brand.Logo);
                using var img = Image.FromStream(ms);
                LogoPictureBox.Image = new Bitmap(img);
            }
            DeleteBrandbutton.Enabled = true;
        }

        private void PrepareNewBrand()
        {
            _editingBrand = null;
            BrandDataGridView.ClearSelection();
            brandFormGroup.Text = "Brand Details (New Brand)";
            BrandIDtextBox.ReadOnly = false;
            GenerateBrandIDbutton.Enabled = true;
            BrandIDtextBox.Text = BrandIDGenarator.GenerateBrandID();
            BrandCodetextBox.Clear();
            BrandNametextBox.Clear();
            ManufacturertextBox.Clear();
            CountrytextBox.Clear();
            WebsitetextBox.Clear();
            ClearBrandLogo();
            BrandIsActivecheckBox.Checked = true;
            BrandDescriptiontextBox.Clear();
            DeleteBrandbutton.Enabled = false;
        }

        private void BrowseLogobutton_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Select Brand Logo",
                Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            var info = new FileInfo(dlg.FileName);
            if (info.Length > UserController.MaxPhotoBytes)
            {
                MessageBox.Show("Logo exceeds 5 MB limit.", "Image Too Large", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var stream = File.OpenRead(dlg.FileName);
            using var img = Image.FromStream(stream);
            ClearBrandLogo();
            LogoPictureBox.Image = new Bitmap(img);
        }

        private void ClearBrandLogo()
        {
            Image? prev = LogoPictureBox.Image;
            LogoPictureBox.Image = null;
            prev?.Dispose();
        }

        private void SaveBrandbutton_Click(object? sender, EventArgs e)
        {
            byte[] logo = Array.Empty<byte>();
            if (LogoPictureBox.Image != null)
            {
                using var ms = new MemoryStream();
                LogoPictureBox.Image.Save(ms, ImageFormat.Png);
                logo = ms.ToArray();
            }

            var model = new Brand(
                brandID: BrandIDtextBox.Text.Trim().ToUpperInvariant(),
                brandName: BrandNametextBox.Text.Trim(),
                brandCode: BrandCodetextBox.Text.Trim().ToUpperInvariant(),
                manufacturerName: ManufacturertextBox.Text.Trim(),
                countryOfOrigin: CountrytextBox.Text.Trim(),
                website: WebsitetextBox.Text.Trim(),
                logo: logo,
                description: BrandDescriptiontextBox.Text.Trim(),
                isActive: BrandIsActivecheckBox.Checked,
                createdBy: "System",
                updatedBy: "System");

            bool ok = _editingBrand == null
                ? BrandController.AddBrand(model, out string err)
                : BrandController.UpdateBrand(model, out err);

            if (!ok)
            {
                MessageBox.Show(err, "Brand Validation / DB Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Brand '{model.BrandName}' saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadBrands(model.BrandID);
        }

        private void DeleteBrandbutton_Click(object? sender, EventArgs e)
        {
            if (_editingBrand == null) return;
            if (MessageBox.Show($"Delete Brand '{_editingBrand.BrandName}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            if (!BrandController.DeleteBrand(_editingBrand.BrandID, out string err))
            {
                MessageBox.Show(err, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadBrands();
            PrepareNewBrand();
        }
    }
}
