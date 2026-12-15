using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BankApplication.DataBase;

namespace BankApplication
{
    public class Client
    {
        public int Id { get; init; }
        public ClientType ClientType { get; init; }
        public string Login { get; private set; }
        public string Password { get; private set; }
        public string Name1 { get; private set; }
        public string Name2 { get; private set; }
        public string Name3 { get; private set; }
        public string DateBirth { get; private set; }
        public string NumberPhone { get; private set; }
        public string Mail { get; private set; }
        public DateTime CreateAt { get; init; }

        public List<BankCard> Cards { get; internal set; }
        public List<PaymentAccountNaturalPerson> PaymentAccounts { get; internal set; }

        private Client() { } // Защита чтобы никто не мог создать пустого клиента (в обход)

        public static async Task<Client> CreateClientAsync(StructDataClientForAuth dataClient)
        {
            var find = await FindCardsAndPaymentClient(dataClient.Id);

            return new Client
            {
                Id = dataClient.Id,
                ClientType = (ClientType)dataClient.ClientType,
                Login = dataClient.Login,
                Password = dataClient.Password,
                Name1 = dataClient.Name1,
                Name2 = dataClient.Name2,
                Name3 = dataClient.Name3,
                DateBirth = dataClient.DateBirth,
                NumberPhone = dataClient.NumberPhone,
                Mail = dataClient.Mail,
                CreateAt = dataClient.CreateAt,
                Cards = find.Cards,
                PaymentAccounts = find.PaymentAccounts
            };
        }

        public async Task RefreshCardsAndAccountsAsync()
        {
            var find = await FindCardsAndPaymentClient(Id);
            Cards = find.Cards;
            PaymentAccounts = find.PaymentAccounts;
        }

        public async Task<StructChangeDataClient> PrepareChangeDataClient(string newData, EnumChangeDataClient type)
        {
            if (type == EnumChangeDataClient.Login)
            {
                await TryReg.TryLoginReg(newData);

                #region Объект возврата
                var outStruct = new StructChangeDataClient
                {
                    IdClient = Id,
                    CurrentLogin = Login,
                    NewLogin = newData,
                    CurrentPassword = Password,
                    NewPassword = Password,
                    CurrentMail = Mail,
                    NewMail = Mail
                };
                #endregion

                return outStruct;
            }
            else if (type == EnumChangeDataClient.Password)
            {
                TryReg.TryPasswordReg(newData);

                #region Объект возврата
                var outStruct = new StructChangeDataClient
                {
                    IdClient = Id,
                    CurrentLogin = Login,
                    NewLogin = Login,
                    CurrentPassword = Password,
                    NewPassword = newData,
                    CurrentMail = Mail,
                    NewMail = Mail
                };
                #endregion

                return outStruct;
            }
            else
            {
                await TryReg.TryMailReg(newData);

                #region Объект возврата
                var outStruct = new StructChangeDataClient
                {
                    IdClient = Id,
                    CurrentLogin = Login,
                    NewLogin = Login,
                    CurrentPassword = Password,
                    NewPassword = Password,
                    CurrentMail = Mail,
                    NewMail = newData
                };
                #endregion

                return outStruct;
            }
        }
        public async Task ChangeDataClient(StructChangeDataClient preview)
        {
            bool IsDbUpdate = await DataBase.ChangeDataClient(preview);

            if (!IsDbUpdate)
                throw new Exception("Что-то пошло не так при изменении личных данных. Повторите пропытку позже или обратитесь в поддержку.");

            Login = preview.NewLogin;
            Password = preview.NewPassword;
            Mail = preview.NewMail;
        }

    }

    public class Admin
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string SecureCode { get; set; }
        public int Status { get; set; }

        // Методы
        //----------------------[Принять запрос]------------------------//
        public async Task ApplyRequest(int idRequest, int indexRequest)
        {

        }

        //----------------------[Ответить на запрос]------------------------//
        public async Task AnswerRequest(int clientId, int idRequest, string answer, string comment, int indexMyRequest,
            int typeRequest, decimal newDeposit, int idCard, string typeCard, string newCardNumber, string cardNumber)
        {
            
        }
    }

    public static class Session
    {
        public static Client CurrentClient { get; set; }
        public static Admin CurrentAdmin { get; set; }
    }

    #region Проверка введенных данных
    internal class TryReg
    {
        static void Main()
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        #region Логин (Login)
        public async static Task TryLoginReg(string login)
        {
            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(login)) throw new Exception("Поле логина не может быть пустым!");

            // Провенрка на длинну
            if (login.Length < 4 || login.Length > 12) throw new Exception("Длина логина должна быть не менее 4 и не более 12 символов!");

            // Проверка на допустимые символы
            foreach (char symb in login)
            {
                if (char.IsLetterOrDigit(symb)) continue;
                else throw new Exception("Недопустимые символы в поле логина!");
            }

            // Проверка есть ли пользователь с таким логином в БД
            if (await DataBase.CheckLoginForReg(login)) throw new Exception("Пользователь с таким логином уже существует!");
        }
        #endregion

        #region Пароль (Password)
        public static void TryPasswordReg(string password)
        {
            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(password)) throw new Exception("Поле пароля не может быть пустым!");

            // Провенрка на длинну
            if (password.Length < 6 || password.Length > 18) throw new Exception("Длина пароля должна быть не менее 6 и не более 18 символов!");

            // Проверка на допустимые символы
            foreach (char symb in password)
            {
                if (char.IsLetterOrDigit(symb) | (symb == '-') | (symb == '_') | (symb == '.') | (symb == '!') | (symb == '+')) continue;
                else throw new Exception("Недопустимые символы в поле пароля!");
            }
        }
        #endregion

        #region ФИО (Name1, Name2, Name3)
        public static void TryNameReg(string name1)
        {
            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(name1)) throw new Exception("Заполните поля 'Имя' и 'Фамилия'.");

            // Провенрка на длинну
            if (name1.Length < 2 || name1.Length > 18) throw new Exception("В поле должно содержаться не менее 2 и не более 18 символов!");

            // Проверка на допустимые символы
            foreach (char symb in name1)
            {
                if (char.IsLetter(symb)) continue;
                else throw new Exception("Недопустимые символы в поле!");
            }

            // Проверка на первую заглавную букву
            char[] char_name1 = name1.ToCharArray();
            if (char.IsLower(char_name1[0])) throw new Exception("Первая буква должна быть заглавной!");
        }
        #endregion

        #region Номер телефона (NumberPhone)
        public static void TryNumberReg(string numberPhone)
        {
            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(numberPhone)) throw new Exception("Заполните поле 'Номер телефона'.");

            // Провенрка на длинну
            if (numberPhone.Length != 11) throw new Exception("Номер должен содержать 11 цифр!");

            // Проверка на допустимые символы
            foreach (char symb in numberPhone)
            {
                if (char.IsDigit(symb)) continue;
                else throw new Exception("Недопустимые символы в поле для номера! Только цифры!");
            }

            // Проверка на первую цифру (7 или 8)
            char[] char_name1 = numberPhone.ToCharArray();
            if (char_name1[0] == '7' || char_name1[0] == '8') {  }
            else throw new Exception("Первая цифра должна быть 7 или 8!");
        }
        #endregion

        #region Почта (Mail)
        public async static Task TryMailReg(string mail)
        {
            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(mail)) throw new Exception("Заполните поле 'Почта'.");

            // Провенрка на длинну
            if (mail.Length < 4 || mail.Length > 20) throw new Exception("Длина почты должна быть не менее 4 и не более 20 символов!");

            // Проверка формата почты через Регулярное выражение
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(mail, emailPattern)) { throw new Exception("Неверный формат почты! Пример: example@mail.com"); }

            // Проверка есть ли пользователь с таким логином в БД
            if (await DataBase.CheckMailForReg(mail)) throw new Exception("Пользователь с такой почтой уже существует!");
        }
        #endregion

        #region Дата рождения (DateBirth)
        public static void TryDateBirthReg(string year, string mounth, string day)
        {
            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(year)) throw new Exception("Заполните поле 'Год'.");
            if (string.IsNullOrWhiteSpace(mounth)) throw new Exception("Заполните поле 'Месяц'.");
            if (string.IsNullOrWhiteSpace(day)) throw new Exception("Заполните поле 'День'.");
        }
        #endregion

        #region Введенное число на тип Decimal
        public static decimal TryDecimal(string amount)
        {
            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(amount)) throw new Exception("Поле не может быть пустым!");

            // Проверка на число
            if (!decimal.TryParse(amount, out decimal result)) throw new Exception("Введите число!");

            return result;
        }
        #endregion

        #region Проверка лицевого счета
        public static void TryPersonalAccount(string amount)
        {
            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(amount)) throw new Exception("Поле не может быть пустым!");

            // Проверка на число
            if (!decimal.TryParse(amount, out _)) throw new Exception("Номер лицевого счета не может содержать буквы!");
        }
        #endregion

        #region Текст
        public static void TryString(string text, int minCount, int maxCount)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new Exception("Поле не может быть пустым!");

            foreach (char symb in text)
            {
                if (char.IsLetterOrDigit(symb) || char.IsWhiteSpace(symb) || char.IsControl(symb) || (symb == '-') || (symb == ',') || (symb == ':') || (symb == '_') || (symb == '.') || (symb == '!') || (symb == '+') || (symb == ' ')) continue;
                else throw new Exception($"Недопустимый символ: '{symb}'.");
            }

            if (text.Length < minCount || text.Length > maxCount)
                throw new ArgumentOutOfRangeException($"Длина сообщения должна быть не менее {minCount} и не более {maxCount} символов!");
        }
        #endregion

        #region Генерация номера карты
        public static string GenerateCardNumber(int clientId, string cardTypePrefix)
        {
            // Получаем 10-значный Timestamp (секунды с 1970 года)
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            // Форматируем ID клиента, чтобы он занимал строго 6 цифр
            string formattedClientId = clientId.ToString().PadLeft(6, '0');

            // Номер
            string cardNumber = $"{cardTypePrefix}{timestamp}{formattedClientId}";

            return cardNumber;
        }
        #endregion

        #region Проверка суммы для перевода
        public static (string Message, decimal AmountTransfer, Color ColorText, bool IsTransferAmount) TryTransferAmount(string amount)
        {
            amount = amount.Replace('.', ',');

            if (decimal.TryParse(amount, out decimal result) && result > 0)
            {
                string message = $"Перевод {result} рублей";        // Текст
                var color = Color.Tan;                              // Цвет текста

                return (message, result, color, true);
            }
            else
            {
                string message = "Введите число больше нуля";
                decimal amountResult = -1;
                var color = Color.Red;

                return (message, amountResult, color, false);
            }
        }
        #endregion
    }
    #endregion
}
