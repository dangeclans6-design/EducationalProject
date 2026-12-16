using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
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
            var find = await FindCardsAndPaymentClientAsync(dataClient.Id);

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
            var find = await FindCardsAndPaymentClientAsync(Id);
            Cards = find.Cards;
            PaymentAccounts = find.PaymentAccounts;
        }

        public async Task<StructChangeDataClient> PrepareChangeDataClient(string newData, EnumChangeDataClient type)
        {
            if (type == EnumChangeDataClient.Login)
            {
                await TryReg.TryLoginRegAsync(newData);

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
}
