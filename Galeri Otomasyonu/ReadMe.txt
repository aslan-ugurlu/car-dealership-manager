TR:
1. Projeyi Visual Studio 2022 ile açın.

2. App.config dosyasında kullanacağınız veritabanı bağlantısını ayarlayın.

3. Program.cs içerisinde başlangıç ekranını aşağıdaki gibi ayarlayın:

Application.Run(new registerscreen());

4. Uygulamayı çalıştırarak kayıt ekranından bir hesap oluşturun.

5. Hesap oluşturulduktan sonra veritabanı otomatik olarak oluşturulacaktır.

6. Ardından Program.cs içerisinde başlangıç ekranını şu şekilde değiştirin:

Application.Run(new loginscreen());

7. Uygulamayı yeniden çalıştırarak giriş yapabilirsiniz.

ENG:
1. Open the project using Visual Studio 2022.

2. Configure the database connection you want to use in the App.config file.

3. In Program.cs, set the startup screen as follows:

Application.Run(new registerscreen());

4. Run the application and create a new account from the registration screen.

5. After creating the account, the database will be generated automatically.

6.Then change the startup screen in Program.cs to:

Application.Run(new loginscreen());

7.Run the application again and log in to start using the system