using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace demdem.Resources
{
    /// <summary>
    /// Логика взаимодействия для ListOfProductGuest.xaml
    /// </summary>
    public partial class ListOfProductGuest : Window
    {
        public ListOfProductGuest()
        {
            InitializeComponent();
            LoadProductList();
        }

        private void LoadProductList()
        {
            try
            {
                using(var dbContext = new ShoeShopEntity())
                {
                    var products = (from Product in dbContext.Products
                                    join ProductNamess in dbContext.ProductNamess
                                    on Product.idProductName equals ProductNamess.id
                                    join Providers in dbContext.Providers
                                    on Product.idProvider equals Providers.id
                                    join Producers in dbContext.Producers
                                    on Product.idProducer equals Producers.id
                                    join ProductCategories in dbContext.ProductCategories
                                    on Product.idCategory equals ProductCategories.id
                                    select new
                                    {
                                        Product.article,
                                        Product.ProductCategories.categoryName,
                                        Product.ProductNamess.productName,
                                        Product.description,
                                        Product.Producers.producerName,
                                        Product.Providers.providerName,
                                        Product.price,
                                        Product.measurementUnit,
                                        Product.quantity,
                                        Product.discount
                                    }).ToList();
                    ListofProduct.SelectedValuePath = "articleNumber";
                    ListofProduct.ItemsSource = products;
                }
            }
            catch
            {
                MessageBox.Show($" Произошла ошибка загрузки данных из базы." + $"Обратитесь к системному администратору.",
                    "Ошибка загрузки базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btBackClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
