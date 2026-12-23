public ProductsWindow(string fullName) // принимает ФИО или "Гость"
{
    InitializeComponent();
    UserNameText.Text = fullName; // выводит ФИО в правый верхний угол
    try
    {
        ShoeStoreDBEntities db = new ShoeStoreDBEntities(); // подключение к БД
        ProductsGrid.ItemsSource = db.Products
            .Select(p => new
            {
                Артикул = p.Article,
                Наименование = p.ProductName,
                Категория = p.Categories.CategoryName,
                Производитель = p.Manufacturers.ManufacturerName,
                Поставщик = p.Suppliers.SupplierName,
                Цена = p.Price,
                Скидка = p.Discount,
                Остаток = p.StockQuantity,
                Описание = p.Description
            })
            .ToList(); // грузим все товары
    }
    catch (Exception ex) { MessageBox.Show(ex.Message); }
}

// Кнопка «Выход»
private void Button_Click(object sender, RoutedEventArgs e)
{
    new MainWindow().Show(); // обратно на вход
    this.Close();
}
