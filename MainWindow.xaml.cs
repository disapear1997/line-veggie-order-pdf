
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static VegetableClassification.MainWindow;
using System.Text;
using System.Linq;
using System.Diagnostics;

namespace VegetableClassification
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Product> Products { get; set; }
        public List<Product> total_Products { get; set; }
        public Dictionary<string, List<Product>> Customer = new Dictionary<string, List<Product>>();


        public MainWindow()
        {
            InitializeComponent();

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Products = new List<Product>
            {
                new Product { Name = "蒜頭", Quantity = 0, Category = "辛香料" },
                new Product { Name = "紅蘿蔔絲", Quantity = 0, Category = "辛香料" },
                new Product { Name = "高麗", Quantity = 0, Category = "雜項" },
                new Product { Name = "白蘿蔔", Quantity = 0, Category = "雜項" },
                new Product { Name = "豆干", Quantity = 0, Category = "豆干類" },
                new Product { Name = "海帶絲", Quantity = 0, Category = "豆干類" },
            };
            total_Products = new List<Product>(Products);
            MyDataGrid.ItemsSource = Products;

            



        }

        public class Product
        {
            public string Name { get; set; }
            public int Quantity { get; set; }
            public string Category { get; set; }

            

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string chFontPath = "c:\\windows\\fonts\\kaiu.ttf"; //標楷體                           
            BaseFont baseFont = BaseFont.CreateFont(chFontPath, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            Font chtFont = new Font(baseFont, 12);

            using (MemoryStream stream = new MemoryStream())
            {
                Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                // 總表計算
                foreach (KeyValuePair<String, List<Product>> custom_product in Customer)
                {
                    Trace.WriteLine(custom_product.Key);
                    for (int i = 0; i < custom_product.Value.Count; i++) 
                    {
                        total_Products[i].Quantity += custom_product.Value[i].Quantity;
                        Trace.WriteLine(custom_product.Value[i].Quantity);
                    }
                    
                }

                /////// 總表頁
                pdfDoc.Add(new Paragraph(14f, "總數統計單", chtFont));
                pdfDoc.Add(new Paragraph(14f, "\n", chtFont));
                PdfPTable totaltable = TableCreater(total_Products, "");
                pdfDoc.Add(totaltable);
                pdfDoc.NewPage();




                /////// 辛香料 (包含細部資料)
                PdfPTable spicetable = TableCreater(total_Products, "辛香料");
                pdfDoc.Add(new Paragraph(14f, "辛香料統計單", chtFont));
                pdfDoc.Add(new Paragraph(14f, "\n", chtFont));
                pdfDoc.Add(spicetable);
                pdfDoc.Add(new Paragraph(14f, "-------------------------------------\n", chtFont));
                
                foreach (KeyValuePair<String, List<Product>> singlecustomer in  Customer) 
                {
                    var table = TableCreater(singlecustomer.Value, "辛香料");
                    pdfDoc.Add(new Paragraph(14f, singlecustomer.Key, chtFont));
                    pdfDoc.Add(new Paragraph(14f, "\n", chtFont));
                    pdfDoc.Add(table);
                    pdfDoc.Add(new Paragraph(14f, "\n", chtFont));
                }

                pdfDoc.NewPage();

                // 豆干類
                PdfPTable beentable = TableCreater(total_Products, "豆干類");
                pdfDoc.Add(new Paragraph(14f, "豆干類統計單", chtFont));
                pdfDoc.Add(new Paragraph(14f, "\n", chtFont));
                pdfDoc.Add(spicetable);
                pdfDoc.Add(new Paragraph(14f, "-------------------------------------\n", chtFont));
                foreach (KeyValuePair<String, List<Product>> singlecustomer in Customer)
                {
                    var table = TableCreater(singlecustomer.Value, "豆干類");
                    pdfDoc.Add(new Paragraph(14f, singlecustomer.Key, chtFont));
                    pdfDoc.Add(new Paragraph(14f, "\n", chtFont));
                    pdfDoc.Add(table);
                    pdfDoc.Add(new Paragraph(14f, "\n", chtFont));
                }


                // 其他
                PdfPTable orthertable = TableCreater(total_Products, "雜項");
                pdfDoc.Add(new Paragraph(14f, "雜項統計單", chtFont));
                pdfDoc.Add(new Paragraph(14f, "\n", chtFont));
                pdfDoc.Add(spicetable);
                pdfDoc.Add(new Paragraph(14f, "-------------------------------------\n", chtFont));
                foreach (KeyValuePair<String, List<Product>> singlecustomer in Customer)
                {
                    var table = TableCreater(singlecustomer.Value, "雜項");
                    pdfDoc.Add(new Paragraph(14f, singlecustomer.Key, chtFont));
                    pdfDoc.Add(new Paragraph(14f, "\n", chtFont));
                    pdfDoc.Add(table);
                    pdfDoc.Add(new Paragraph(14f, "\n", chtFont));
                }
                






                pdfDoc.Close();
                
                
                
                
                File.WriteAllBytes("example.pdf", stream.ToArray());
            }
        }

        public PdfPTable TableCreater(List<Product> Products, string Category)
        {
            string chFontPath = "c:\\windows\\fonts\\kaiu.ttf"; //標楷體                           
            BaseFont baseFont = BaseFont.CreateFont(chFontPath, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            Font chtFont = new Font(baseFont, 12);

            List<Product> spiceProducts = new List<Product>(Products);
            if (Category != "")
            {
                spiceProducts = Products.Where(p => p.Category == Category).ToList();
            }
            
            
            
            
            PdfPTable table = new PdfPTable(2); // 3列的表格
            table.AddCell(new PdfPCell(new Phrase("品名", chtFont)));
            table.AddCell(new PdfPCell(new Phrase("數量", chtFont)));
            foreach (Product product in spiceProducts)
            {
                table.AddCell(new PdfPCell(new Phrase(product.Name, chtFont)));
                table.AddCell(new PdfPCell(new Phrase(product.Quantity.ToString(), chtFont)));
            }

            return table;
        }

        private void button_save_Click(object sender, RoutedEventArgs e)
        {
            Customer[customer_name.Text.ToString()] = new List<Product>();

            foreach (Product originalProduct in Products)
            {
                // 創建一個原始產品的深拷貝
                Product copyProduct = new Product
                {
                    // 假設 Product 類有多個屬性，您需要為每個屬性創建副本
                    Category = originalProduct.Category,
                    Name = originalProduct.Name,
                    Quantity = originalProduct.Quantity,
                    // ... 其他需要拷貝的屬性
                };

                // 將副本添加到 Customer 字典中
                Customer[customer_name.Text.ToString()].Add(copyProduct);
            }


            foreach (Product product in Products)
            {
                product.Quantity = 0;
            }

            foreach (Product product in Customer[customer_name.Text.ToString()])
            {
                Trace.WriteLine(product.Quantity);
            }

            MyDataGrid.ItemsSource = null;
            MyDataGrid.ItemsSource = Products;
        }
    }




}
