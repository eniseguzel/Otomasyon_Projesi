using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Data.Entity;
using System.Data.Entity.Core.Common;

namespace Otomasyon_Projesi
{
    public partial class Form_CustomerProduct: Form
    {

        public Form_CustomerProduct()
        {
            InitializeComponent();
        }

        CustomerDbContext db = new CustomerDbContext();

        private void btn_listele_Click(object sender, EventArgs e)
        {
            
            try
            {
                var list = db.CustomerProducts
                    .Include(cp => cp.Customer).Include(cp => cp.Product.Category)
                    .Select(cp => new
                    {
                        cp.CustomerProduct_Id,
                        MüşteriAdı = cp.Customer.Customer_Name,
                        MüşteriSoyadı = cp.Customer.Customer_Surname,
                        ÜrünAdı = cp.Product.Product_Name,
                        ÜrünFiyatı = cp.Product.Product_Price,
                        Kategori = cp.Product.Category.Category_Name,
                    })
                    .ToList();
                dataGridView1.DataSource = list;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.Columns["CustomerProduct_Id"].Visible = false;
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void Form_CustomerProduct_Load(object sender, EventArgs e)
        {
            lbl_1.Visible = false;
            lbl_2.Visible = false;
            try
            {
                combo_customer.DataSource = db.Customers
                .OrderBy(c => c.Customer_Name)
                .Select(c => new
                {
                    c.Customer_Id,
                    FullName = c.Customer_Name + " " + c.Customer_Surname
                })
                .ToList();
                combo_customer.DisplayMember = "FullName";
                combo_customer.ValueMember = "Customer_Id";

                combo_product.DataSource = db.Products
                    .Include(p => p.Category)
                    .OrderBy(p => p.Product_Name)
                    .Select(p => new
                    {
                        p.Product_Id,
                        ProductInfo = p.Product_Name + " " + p.Product_Price + "₺ (" + p.Category.Category_Name + ")"
                    })
                    .ToList();
                combo_product.DisplayMember = "ProductInfo";
                combo_product.ValueMember = "Product_Id";

                btn_listele.PerformClick();
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {
                int selectedCustomerId = (int)combo_customer.SelectedValue;
                int selectedProductId = (int)combo_product.SelectedValue;

                var newRecord = new CustomerProduct
                {
                    Customer_Id = selectedCustomerId,
                    Product_Id = selectedProductId
                };

                db.CustomerProducts.Add(newRecord);
                db.SaveChanges();

                MessageBox.Show("Kayıt başarıyla eklendi.");

                btn_listele.PerformClick();
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult sonuc = MessageBox.Show(
                            "Silmek istediğinize emin misiniz?",
                            "Silme Onayı",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);
                if(sonuc == DialogResult.Yes)
                {
                    if(dataGridView1.CurrentRow != null)
                    {
                        int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CustomerProduct_Id"].Value);
                        var recortedToDelete = db.CustomerProducts.Find(selectedId);
                        if (recortedToDelete != null)
                        {
                            db.CustomerProducts.Remove(recortedToDelete);
                            db.SaveChanges();

                            MessageBox.Show("Kayıt başarıyla silindi.");

                            btn_listele.PerformClick();
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void rd_1_CheckedChanged(object sender, EventArgs e)
        {
            
            
            try
            {
                
                if (rd_1.Checked)
                {
                    var result = db.CustomerProducts
                        .GroupBy(cp => new
                        {
                            cp.Customer.Customer_Id,
                            cp.Customer.Customer_Name,
                            cp.Customer.Customer_Surname,
                        })
                        .Select(g => new
                        {
                            FullName = g.Key.Customer_Name + " " + g.Key.Customer_Surname,
                            TotalCount = g.Count()
                        })
                        .OrderByDescending(x => x.TotalCount)
                        .FirstOrDefault();
                    lbl_1.Visible = true;
                    if (result != null)
                    {
                        
                        lbl_1.Text = $"{result.FullName} {result.TotalCount} ürün almış.";
                    }
                    else
                    {
                        
                        lbl_1.Text = "Kayıt Bulunamadı.";
                    }
                    
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void rd_2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rd_2.Checked)
                {
                    var result = db.CustomerProducts
                        .Include(cp => cp.Product)
                        .GroupBy(cp => new
                        {
                            cp.Customer.Customer_Id,
                            cp.Customer.Customer_Name,
                            cp.Customer.Customer_Surname
                        })
                        .Select(g => new
                        {
                            FullName = g.Key.Customer_Name + " " + g.Key.Customer_Surname,
                            TotalPrice = g.Sum(cp => cp.Product.Product_Price)
                        })
                        .OrderByDescending(x => x.TotalPrice)
                        .FirstOrDefault();
                    lbl_2.Visible = true;
                    if (result != null)
                    {
                        
                        
                        lbl_2.Text = $"{result.FullName} {result.TotalPrice} TL'lik ürün almış.";
                    }
                    else
                    {
                        
                        
                        lbl_2.Text = "Kayıt Bulunamadı.";
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void btn_form_customer_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            this.Hide();
            frm.ShowDialog();
            this.Close();
        }
    }
}
