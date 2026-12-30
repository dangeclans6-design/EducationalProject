using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BankApplication
{
    #region Enum
    public enum CashBackStatus
    {
        NoCashback = 0,         // Сумма < 10000, кэшбека не будет
        NormalCashback = 1,     // Обычный кэшбек, всё в пределах лимита
        LimitExceede = 2        // Кэшбек превысит лимит, часть сгорит
    }

    public enum CardStatus
    {
        Frozen = 0,     // Заморожена
        Active = 1,     // Активна
        Closed = 2      // Закрыта
    }

    public enum AccountStatus
    {
        Frozen = 0,     // Заморожен
        Active = 1,     // Активен
        Closed = 2      // Закрыт
    }

    public enum ClientType
    {
        Individual = 0,  // Физическое лицо
        Business = 1     // Юридическое лицо (Бизнес)
    }

    public enum TypeRequest
    {
        ChangeLimitDeposit = 0,     // Изменить депозит
        CloseCard = 1,              // Закрыть карту
        OpenCard = 2                // Открыть карту
    }

    public enum TypeCard
    {
        DebitCard = 0,      // Дебетовая карта
        CreditCard = 1      // Кредитная карта
    }

    public enum Currency
    {
        RUB = 0,        // Валюта рубли
        USD = 1,        // Валюта доллары
        EUR = 2         // Валюта евро
    }

    public enum EnumChangeDataClient
    {
        Login = 0,          // Изменить логин
        Password = 1,       // Изменить пароль
        Mail = 2            // Изменить почту
    }

    public enum PaymentCategories
    {
        UtilitiesServices = 0,           // ЖКХ
        MobileCommunication = 1,         // Мобильная связь
        InternetAndTelevision = 2        // Интернет, ТВ и телефония

    }

    public enum TypeButtonCardItem
    {
        Replenish = 0,
        Pay = 1,
        Transfer = 2,
        Requisites = 3,
        BlockCard = 4
    }
    #endregion

    #region StructChangeDataClient
    public struct StructChangeDataClient
    {
        public int IdClient;
        public string CurrentLogin;
        public string NewLogin;
        public string CurrentPassword;
        public string NewPassword;
        public string CurrentMail;
        public string NewMail;

    }
    #endregion

    #region StructDataClientForAuth
    public struct StructDataClientForAuth
    {
        public int Id;
        public int ClientType;
        public string Login;
        public string Password;
        public string Name1;
        public string Name2;
        public string Name3;
        public string DateBirth;
        public string NumberPhone;
        public string Mail;
        public DateTime CreateAt;
    }
    #endregion

    #region StructFindCardsPaymentClient
    public struct StructFindCardsPaymentClient
    {
        public List<BankCard> Cards;
        public List<PaymentAccountNaturalPerson> PaymentAccounts;
    }
    #endregion


    #region Классы-хранилища для методов перевода
    public class BasePrepareTransfer
    {
        public decimal TotalAmount { get; init; }                    // Сумма перевода

        public int IdSource { get; init; }
        public decimal CurrentBalanceSource { get; init; }
        public decimal NewBalanceSource { get; init; }             // Заранее вычесленный новый баланс

        public int IdTarget { get; init; }
        public decimal CurrentBalanceTarget { get; init; }
        public decimal NewBalanceTarget { get; init; }             // Заранее вычесленный новый баланс

        public PaymentAccountNaturalPerson TargetAccount { get; init; }                     // Счет получателя
    }

    public class DebitCardPrepareTransfer : BasePrepareTransfer { }

    public class PaymentAccountNaturalPersonPrepareTransfer : BasePrepareTransfer { }

    #endregion

    #region Классы-хранилища для методов пополнения
    public abstract class BasePrepareReplenish
    {
        public decimal TotalAmount { get; init; }

        public int IdTarget { get; init; }
        public decimal CurrentBalanceTarget { get; init; }
        public decimal NewBalanceTarget { get; init; }        

        public int IdSource { get; init; }
        public decimal CurrentBalanceSource { get; init; }
        public decimal NewBalanceSource { get; init; }        

        public PaymentAccountNaturalPerson SourceAccount { get; init; }
    }

    public class DebitCardPrepareReplenish : BasePrepareReplenish { }

    public class PaymentAccountPrepareReplenish : BasePrepareReplenish { }
    #endregion

    #region Классы-хранилища для методов оплаты
    public abstract class BasePreparePay
    {
        public decimal TotalAmount { get; init; }                                       // Сумма оплаты

        public int IdSource { get; init; }
        public decimal CurrentBalanceSource { get; init; }
        public decimal NewBalanceSource { get; init; }                    // Заранее вычесленный новый баланс

        public int IdTarget { get; init; }
        public decimal CurrentBalanceTarget { get; init; }
        public decimal NewBalanceTarget { get; init; }
    }

    public class DebitCardPreparePay : BasePreparePay
    {                       
        public int IdCard { get; init; }
        public decimal CurrentBalanceCashback { get; init; }
        public decimal NewBalanceCashback { get; init; }

        public decimal CashbackAmount { get; init; }
        public CashBackStatus CashbackStatus { get; init; }
    }

    public class PaymentAccountNaturalPersonPreparePay : BasePreparePay { }
    #endregion
}
