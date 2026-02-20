using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TechMaster.Infrastructure.Commands;
using TechMaster.Infrastructure.Services;
using TechMaster.Models;

namespace TechMaster.ViewModels
{
    internal class AuthorizationWndViewModel : Base.BaseViewModel
    {
        private EFDataService _context;
        private Views.Wnds.AuthorizationWnd _authorizationWnd;
        private string _imagesPath;
        private string _imagePath;

        public RelatedCommand LoginCommand { get; }
        public RelatedCommand ReloadCaptchaCommand { get; }

        private string _phone;
        private string _password;
        private string _captchaText;
        private ImageSource _image; 

        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value); 
        }
        public string Password
        {
            get => _password;
            set => Set(ref _password, value);
        }
        public string CaptchaText
        {
            get => _captchaText;
            set => Set(ref _captchaText, value);
        }

        public ImageSource Image
        {
            get => _image;
            private set => Set(ref _image, value);
        }

        private void OnReloadCaptcha(object p)
        {
            LoadRandomImage();
        }
        /// <summary>
        /// обработчик кнопки "Войти"
        /// </summary>
        /// <param name="p">ссылка на объект, вызвавший событие</param>
        private void OnLoginCommand(object p)
        {
            if (_phone == null || _phone == "") //пустое поле телефона
            {
                MessageBox.Show("Введите номер телефона!");
                LoadRandomImage();
                return;
            }
            if (_password == null || _password == "") //пустое поле пароля
            {
                MessageBox.Show("Введите пароль!");
                LoadRandomImage();
                return;
            }
            if (_captchaText == null || _captchaText == "") //пустое поле капчи
            {
                MessageBox.Show("Введите текст с картинки!");
                LoadRandomImage();
                return;
            }
            if ( _imagesPath+_captchaText+".jpeg" != _imagePath) //проверка соответствия текста капчи
            {
                MessageBox.Show("Текст не совпадает с изображением!");
                LoadRandomImage();
                return;
            }
            Employee manager = _context.GetManagers() //выбор из базы данных менеджера с необходимым телефоном
                .Where(m => m.Person.Phone == _phone)
                .FirstOrDefault();
            string password = manager?.Passwd; //присваивает пароль, если сотрудник найден, иначе - null
            if (password == null) //если пароль равен null
            {
                MessageBox.Show("Неверный номер телефона или пароль");
                LoadRandomImage();
                return;
            }
            if (PasswordHasher.VerifyHashedPassword(password, _password)) //проверка соответствия пароля из базы и введенного пароля
            {
                MessageBox.Show($"Добро пожаловать, {manager.Person.Surname} {manager.Person.FirstName}!");
                Views.Wnds.WorkingWnd workingWnd = new Views.Wnds.WorkingWnd(manager);
                workingWnd.Show();
                _authorizationWnd.Close();
            }
            else
            {
                MessageBox.Show("Неверный номер телефона или пароль");
            }
        }
        /// <summary>
        /// Загрузка случайного изображения
        /// </summary>
        private void LoadRandomImage()
        {
            Random random = new Random();
            var images = Directory.GetFiles(_imagesPath).ToArray(); //получение изображений из указанной папки
            _imagePath = images[random.Next(images.Length)]; //получение адреса случайного изображения из массива
            var bitmap = new BitmapImage(); //создание изображения 
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(_imagePath); //адрес изображения
            bitmap.CacheOption = BitmapCacheOption.OnLoad; //кэширование в памяти изображения при загрузке
            bitmap.EndInit();
            Image = bitmap; //присвоению объекту разметки Image изображения
            CaptchaText = ""; //сброс текста в поле ввода текста с картинки
        }

        public AuthorizationWndViewModel(Views.Wnds.AuthorizationWnd authorizationWnd)
        {
            _authorizationWnd = authorizationWnd;
            _context = new EFDataService();
            LoginCommand = new RelatedCommand(OnLoginCommand);
            ReloadCaptchaCommand = new RelatedCommand(OnReloadCaptcha);
            _imagesPath = "C:/Users/Lenovo/OneDrive/Документы/Колледж/Головко/images/images/captcha/";
            LoadRandomImage();
        }
    }
}
