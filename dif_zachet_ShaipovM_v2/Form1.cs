using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace dif_zachet_ShaipovM_v2
{
    public partial class Form1 : Form
    {
        public List<Product> products = new List<Product>();
        public List<InventoryItem> inventory;
        public List<GroupResult> groupedResults;
        public List<string> availableGroups = new List<string> { "sdfadsf", "sdfadsf", "sdfadsf" };
        public Form1()
        {
            InitializeComponent();
            InitializeData();
            
            LoadGroupsCombobox();
        }

        public void InitializeData()
        {
            

                var p = File.ReadAllLines("Product.txt");
                foreach (string s in p)
                {
                    string[] mas = s.Split();
                    Product q = new Product();
                    q.Id = int.Parse(mas[0]);
                    q.Name = mas[1];
                    products.Add(q);
                }


                groupedResults = new List<GroupResult>();
                availableGroups = inventory.Select(i => i.GroupName).Distinct().ToList();
            
            

            }

        public void LoadGroupsCombobox()
        {
            CB.Items.Clear();
            foreach (var group in availableGroups)
            {
                CB.Items.Add(group);
            }
            if (CB.Items.Count > 0)
            {
                CB.SelectedIndex = 0;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //name
            groupedResults = (from inv in inventory
                              join prod in products on inv.ProductId equals prod.Id
                              orderby inv.ProductId , inv.GroupName
                              select new GroupResult
                              {
                                  GroupName = inv.GroupName,
                                  ProductId = prod.Id,
                                  ProductName = prod.Name,
                                  Price = inv.Price,
                                  InventoryNumber = inv.InventoryNumber
                              }).ToList();
            DisplayResult();
                              
        }
        private void button2_Click(object sender, EventArgs e)
        {
            //id tovar
            groupedResults = (from inv in inventory
                              join prod in products on inv.ProductId equals prod.Id
                              orderby inv.GroupName, inv.ProductId
                              select new GroupResult
                              {
                                  GroupName = inv.GroupName,
                                  ProductId = prod.Id,
                                  ProductName = prod.Name,
                                  Price = inv.Price,
                                  InventoryNumber = inv.InventoryNumber
                              }).ToList();
            DisplayResult();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {

                //price
                double minprice = double.Parse(txtminprice.Text);
                double maxprice = double.Parse(txtmaxprice.Text);
                groupedResults = (from inv in inventory
                                  join prod in products on inv.ProductId equals prod.Id
                                  orderby inv.Price
                                  select new GroupResult
                                  {
                                      GroupName = inv.GroupName,
                                      ProductId = prod.Id,
                                      ProductName = prod.Name,
                                      Price = inv.Price,
                                      InventoryNumber = inv.InventoryNumber
                                  }).ToList();
                DisplayResult();
            }
            catch
            {
                MessageBox.Show("Введите корректные числовые значения для диапозона");
            }
        }


        public void DisplayResult()
        {
            dataGridView.Rows.Clear();
            if (groupedResults.Count == 0)
            {
                dataGridView.Rows.Add("нет данных");
            }
            var groupByGroup = groupedResults.GroupBy(r => r.GroupName).OrderBy(g => g.Key);
            foreach (var group in groupByGroup)
            {
                dataGridView.Rows.Add($"{group.Key} - { group.Count()} ед");
                foreach (var item in group)
                {
                    dataGridView.Rows.Add(
                        item.ProductId,
                        item.ProductName,
                        item.Price,
                        item.InventoryNumber
                        );
                }
            }
            
        }







































































        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        
    }
}
