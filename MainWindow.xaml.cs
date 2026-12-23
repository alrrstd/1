// Кнопка «Войти»
private void Button_Click(object sender, RoutedEventArgs e)
{
    try
    {
        ShoeStoreDBEntities db = new ShoeStoreDBEntities(); // подключение к БД
        var user = db.Users.FirstOrDefault(u => u.Login == LoginBox.Text && u.Password == PasswordBox.Text); // поиск по логину и паролю
        if (user == null) // если не нашли
        {
            MessageBox.Show("Неверный логин или пароль!");
            return; // стоп, дальше не пускаем
        }
        new ProductsWindow(user.FullName).Show(); // открываем каталог и передаём ФИО
        this.Close(); // закрываем окно входа
    }
    catch (Exception ex) { MessageBox.Show(ex.Message); } // защита от вылета
}

// Кнопка «Войти как гость»
private void Button_Click_1(object sender, RoutedEventArgs e)
{
    new ProductsWindow("Гость").Show(); // передаём слово "Гость"
    this.Close();
}
