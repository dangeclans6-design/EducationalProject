using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace BankApplication
{
    #region IName
    public interface IName
    {
        string Name { get; }         // Имя объекта
    }
    #endregion

    #region ISource
    public interface ISource : IName
    {
        bool PossibleToWithdraw(decimal amount);                              // Проверка для source-объекта
        BasePreparePay PreparePay(decimal amount, ITarget target);            // Проверка перед оплатой
        Task Pay(BasePreparePay preview);                                     // Оплата
    }
    #endregion

    #region ITarget
    public interface ITarget : IName
    {
        bool CanDeposit(decimal amount);                                                   // Проверка для target-объекта
        BasePrepareReplenish PrepareReplenishBalance(decimal amount, ISource source);      // Проверка перед пополнением баланса
        Task ReplenishBalance(BasePrepareReplenish preview);                               // Пополнить баланс карты
    }
    #endregion

    #region ITransferable
    public interface ITransferable : ISource
    {
        BasePrepareTransfer PrepareTransfer(decimal amount, ITarget target);          // Проверка перед перевовдом
        Task Transfer(BasePrepareTransfer preview);                                   // Перевести
    }
    #endregion

    #region ICashback
    public interface ICashbackTarget
    {
        double CashbackRate { get; }                                  // Общий кешбек объекта на всю сумму оплаты (онлайн магазина, продуктового магазина и т.д.)
        decimal MinCashbackAmount { get; }                            // Минимальная сумма оплаты для начисления кешбека
    }
    #endregion

    #region ICashbackCard
    public interface ICashbackCard
    {
        decimal BalanceCashback { get; }                // Баланс кешбека
        decimal LimitCashback { get; }                  // Лимит баланса кешбека
        decimal MinCashbackAmount { get; }              // Минимальная сумма оплаты для начисления кешбека
        bool IsCashbackEnabled { get; }                 // Доступна ли функция кешбека
    }
    #endregion

    #region BankCard
    public abstract class BankCard : ITransferable, ITarget
    {
        private PaymentAccountNaturalPerson paymentAccountCard;
        private string cardNumber;
        private CardStatus status;

        public int Id { get; init; }
        public int ClientId { get; init; }
        public DateTime CreateAt { get; init; }
        public DateTime? CloseAt { get; init; }                                  // Дата закрытия карты (может быть NULL)
        public string Reason { get; set; }
        public virtual string Name { get; }
        public decimal Balance => PaymentAccountCard.Balance;                    // Короткий доступ к балансу

        public string CardNumber
        {
            get => cardNumber;
            init
            {
                if (string.IsNullOrEmpty(value) || value.Length != 20) throw new ArgumentException($"Длина номера карты должна состоять из 20-ти символов.");

                cardNumber = value;
            }
        }
        public CardStatus Status
        {
            get => status;
            set
            {
                status = value;
                if (status == CardStatus.Active)
                    Reason = null;
            }
        }        
        public PaymentAccountNaturalPerson PaymentAccountCard
        {
            get => paymentAccountCard;
            init
            {
                if (value == null) throw new Exception($"Счет карты не может быть пустым (должен быть объект счета).");

                paymentAccountCard = value;
            }
        }        

        public abstract BasePreparePay PreparePay(decimal amount, ITarget target);
        public abstract Task Pay(BasePreparePay preview);

        public abstract BasePrepareReplenish PrepareReplenishBalance(decimal amount, ISource source);
        public abstract Task ReplenishBalance(BasePrepareReplenish preview);               

        public abstract BasePrepareTransfer PrepareTransfer(decimal amount, ITarget target);
        public abstract Task Transfer(BasePrepareTransfer preview);
        
        public virtual bool PossibleToWithdraw(decimal amount)
        {
            return amount > 0 && Status == CardStatus.Active && PaymentAccountCard.Status == AccountStatus.Active;
        }
        public virtual bool CanDeposit(decimal amount)
        {
            return amount > 0 && Status == CardStatus.Active && PaymentAccountCard.Status == AccountStatus.Active;
        }
    }
    #endregion

    #region Debit Card
    public class DebitCard : BankCard, ICashbackCard
    {
        private decimal balanceCashback;
        private decimal minCashbackAmount;

        public override string Name => $"Дебетовая карта *{CardNumber[12..]}";
        public decimal LimitBalance { get; } = 6000000;
        public decimal LimitCashback { get; } = 400000;
        public decimal BalanceCashback
        {
            get => balanceCashback;
            private set
            {
                if (value < 0 || value > LimitCashback) throw new ArgumentOutOfRangeException(nameof(BalanceCashback), $"Свойство должно быть неотрицательным и меньше {LimitCashback} ({nameof(LimitCashback)}).");
                balanceCashback = value;
            }
        }
        public decimal MinCashbackAmount
        {
            get => minCashbackAmount;
            private set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(MinCashbackAmount), $"Свойство должно быть неотрицательным ({nameof(MinCashbackAmount)}).");

                minCashbackAmount = value;
            }
        }
        public bool IsCashbackEnabled { get; set; }


        public override bool PossibleToWithdraw(decimal amount)
        {
            return base.PossibleToWithdraw(amount) && Balance >= amount;
        }
        public override bool CanDeposit(decimal amount)
        {
            return base.CanDeposit(amount) && (Balance + amount <= LimitBalance);
        }


        #region Оплата
        public override BasePreparePay PreparePay(decimal amount, ITarget target)
        {
            if (target is not PaymentAccountLegalType paymentAccount) throw new Exception("Оплата возможна только на юридический расчетный счет.");

            // Стандартные проверки
            bool withdraw = PossibleToWithdraw(amount);
            bool canDeposit = target.CanDeposit(amount);

            if (withdraw && canDeposit)
            {
                decimal newBalanceSource = Balance - amount;                    // Вычисляем новый баланс
                var cashbackStatus = CashBackStatus.NoCashback;                         // По умолчанию кешбека нет
                decimal cashbackAmount = 0;                                     // По умолчанию кешбек равен 0
                decimal newBalanceCashback = BalanceCashback;                          // По умолчанию новый кешбек равен старому

                decimal selectMinAmountCashback = Math.Max(paymentAccount.minCashbackAmount, MinCashbackAmount);

                if (IsCashbackEnabled && amount > selectMinAmountCashback)
                {
                    cashbackAmount = amount * (decimal)(paymentAccount.CashbackRate / 100);
                    newBalanceCashback = BalanceCashback + cashbackAmount;

                    if (newBalanceCashback > LimitCashback)
                    {
                        newBalanceCashback = LimitCashback;
                        cashbackStatus = CashBackStatus.LimitExceede;
                    }
                    else cashbackStatus = CashBackStatus.NormalCashback;
                }
                else cashbackStatus = CashBackStatus.NoCashback;

                #region Объект возврата
                var outDebitCardPreparePay = new DebitCardPreparePay
                {
                    Amount = amount,
                    NewBalanceSource = newBalanceSource,
                    Target = target,
                    CardIdSource = Id,
                    CurrentBalance = Balance,
                    CurrentBalanceCashback = BalanceCashback,
                    CashbackAmount = cashbackAmount,
                    NewBalanceCashback = newBalanceCashback,
                    CashbackStatus = cashbackStatus
                };
                #endregion

                return outDebitCardPreparePay;
            }
            else throw new Exception($"Произошла непредвиденная ошибка!{Environment.NewLine}Пожалуйста, обновите страницу или повторите попытку позже.");
        }

        public override BasePreparePay PreparePay(IEnumerable<ReceiptItem> items, ITarget target)
        {
            if (target is not PaymentAccount) throw new Exception("Оплата возможна только на расчетный счет.");

            var receiptLit = items?.ToList();
            decimal totalAmount = receiptLit.Sum(items => items.TotalPrice);

            bool withdraw = PossibleToWithdraw(totalAmount);
            bool canDeposit = target.CanDeposit(totalAmount);

            if (withdraw && canDeposit)
            {
                decimal newBalanceSource = Balance - totalAmount;                          // Заранее вычисляем новый баланс
                CashBackStatus status;                                          // По умолчанию кешбека нет

                decimal cashbackAmount = 0;                                           // По умолчанию кешбек равен 0
                decimal newCashback = BalanceCashback;                                 // По умолчанию новый кешбек равен старому

                if (IsCashbackEnabled && target.IsCashbackAllowed && amount >= 10000)
                {
                    cashbackAmount = amount * 0.01m;
                    newCashback = BalanceCashback + cashbackAmount;

                    if (newCashback > LimitCashback)
                    {
                        newCashback = LimitCashback;
                        status = CashBackStatus.LimitExceede;
                    }
                    else status = CashBackStatus.NormalCashback;
                }
                else status = CashBackStatus.NoCashback;

                return new DebitCardPreparePay(amount, newBalanceSource, target, Id, Balance, BalanceCashback, cashbackAmount, newCashback, status);
            }
            else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
        }

        public override async Task Pay(BasePreparePay preview)
        {
            if (preview is not DebitCardPreparePay debitPreview) throw new ArgumentException("Неверный тип данных для оплаты дебетовой картой.");

            if (debitPreview.Target is PaymentAccount payment)
            {
                decimal newBalanceTarget = payment.Balance + debitPreview.Amount;                

                bool IsDbUpdate = await DataBase.PayDebitCardToPaymentAccount(debitPreview, payment.Id, payment.Balance, newBalanceTarget);

                if (!IsDbUpdate)
                    throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");

                BalanceCashback = debitPreview.NewBalanceCashback;
                Balance = debitPreview.NewBalanceSource;
            }
            /*
            Тут иного развития события не может быть (else), так как оплата может происходить только на счет
            */
        }
        #endregion


        #region Пополнить баланс
        #region Скрытое описание
        /*
        На данный момент здесь имеется ввиду пополнить со своеей другой карты \ расчетного счета (в дальнейшем, возможно добавится функция пополнения с чужой карты,
        но необходимо подстверждение перевода от владельца в виде смс или др.)
        */
        #endregion
        public override BasePrepareReplenish PrepareReplenishBalance(decimal amount, ISource source)
        {
            bool canDeposit = CanDeposit(amount);                     // Возможно ли цель (target) пополнить
            bool withdraw = source.PossibleToWithdraw(amount);        // Возможно ли с источника (source) списать деньги

            if (withdraw && canDeposit)
            {
                decimal newBalance = Balance + amount;

                return new DebitCardPrepareReplenish(amount, newBalance, source);
            }
            else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
        }
        public async override Task ReplenishBalance(BasePrepareReplenish preview)
        {
            #region Скрытое описание
            /*
            Здесь необходимо разделить логику транзакций по разным типам карт, потому что каждый тип карт находится в своей таблице в БД (DebitCard, CreditCard, PaymentAccount)
            */
            #endregion

            if (preview is not DebitCardPrepareReplenish debitPreview)
                throw new ArgumentException("Неверный тип данных для пополнения дебетовой карты.");             // Защита, если вдруг будет передан неверный тип данных (на всякий случай)

            if (debitPreview.Source is DebitCard card)                                                          // Если источник пополнения - это дебетовая банковская карта
            {
                decimal newBalanceSource = card.Balance - debitPreview.Amount;                                  // Новый баланс карты-источника (source-карты)

                bool IsDbUpdate = await DataBase.ReplenishBalanceDebitCardFromDebitCard(Id, debitPreview.NewBalance, Balance, BalanceCashback, card.Id, newBalanceSource, card.Balance, card.BalanceCashback);

                if (IsDbUpdate)
                {
                    Balance = debitPreview.NewBalance;
                    card.Balance = newBalanceSource;
                }
                else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
            }
            if (debitPreview.Source is PaymentAccount paymentAccount)                                           // Если источник пополнения - это расчетный счет
            {
                decimal newBalanceSource = paymentAccount.Balance - debitPreview.Amount;                        // Новый баланс счета-источника (source-карты)

                bool IsDbUpdate = await DataBase.ReplenishBalanceDebitCardFromPaymentAccountCard(Id, debitPreview.NewBalance, Balance, BalanceCashback, paymentAccount.Id, newBalanceSource);

                if (IsDbUpdate)
                {
                    Balance = debitPreview.NewBalance;
                    paymentAccount.Balance = newBalanceSource;
                }
                else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
            }
        }
        #endregion


        #region Перевод денег

        #region Скрытое описание
        /*
        На данный момент здесь имеется ввиду перевод между своими счетами \ картами
        */
        #endregion
        public override BasePrepareTransfer PrepareTransfer(decimal amount, ITarget target)
        {
            bool withdraw = PossibleToWithdraw(amount);
            bool canDeposit = target.CanDeposit(amount);

            if (withdraw && canDeposit)
            {
                decimal newBalance = Balance - amount;

                return new DebitCardPrepareTransfer(amount, newBalance, target);
            }
            else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
        }

        public async override Task Transfer(BasePrepareTransfer preview)
        {
            if (preview is not DebitCardPrepareTransfer)
                throw new ArgumentException("Неверный тип данных для перевода с дебетовой карты");             // Защита, если вдруг будет передан неверный тип данных (на всякий случай)

            if (preview.Target is DebitCard debit)
            {
                decimal newBalanceTarget = debit.Balance + preview.Amount;

                bool IsDbUpdate = await DataBase.TransferDebitCardToDebitCard(Id, preview.NewBalance, Balance, BalanceCashback, debit.Id, newBalanceTarget, debit.Balance, debit.BalanceCashback);

                if (IsDbUpdate)
                {
                    Balance = preview.NewBalance;
                    debit.Balance = newBalanceTarget;
                }
                else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
            }

            if (preview.Target is PaymentAccount payment)
            {
                decimal newBalanceTarget = payment.Balance + preview.Amount;

                bool IsDbUpdate = await DataBase.TransferDebitCardToPayment(Id, preview.NewBalance, Balance, BalanceCashback, payment.Id, newBalanceTarget, payment.Balance);

                if (IsDbUpdate)
                {
                    Balance = preview.NewBalance;
                    payment.Balance = newBalanceTarget;
                }
                else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
            }
        }
        #endregion


        // Написать функцию "Забрать кешбек"
    }
    #endregion


    #region PaymentAccount (Расчетный счет)
    public abstract class PaymentAccount : ITarget, ITransferable
    {
        private string accountNumber;                                                   // Номер расчетного счета (20 цифр)
        private decimal frozenBalance;                                                   // Заблокированный (замороженный) баланс
        private decimal balance;                                                         // Текущий доступный остаток реальных денег на счете
        private string corAccount;                                                       // Корреспондентский счет банка (20 цифр)
        private string bic;                                                              // БИК (Банковский идентификационный код) банка, в котором открыт этот счет (9 цифр)

        public int Id { get; init;  }                                                   // Id счета в БД
        public int ClientId { get; init; }                                              // Id владельца счета
        public string Name => $"Расчетный счет *{AccountNumber[16..]}";                 // Имя
        public Currency Currency { get; private set; }                                  // Валюта счета
        public AccountStatus Status { get; private set; }                               // Состояние счета
        public string Reason { get; private set; }                                      // Причина статуса
        public DateTime OpenedAt { get; init; }                                         // Дата открытия счета
        public DateTime? ClosedAt { get; private set; }                                 // Дата закрытия счета


        public string AccountNumber
        {
            get => accountNumber;
            init
            {
                if (value.Length != 20) throw new Exception($"Свойтсво {nameof(AccountNumber)} состоять из 20 цифр.");

                accountNumber = value;
            }
        }                                        
        public string Bic
        {
            get => bic;
            init
            {
                if (value.Length != 9) throw new Exception($"Свойтсво {nameof(Bic)} состоять из 9 цифр.");

                bic = value;
            }
        }
        public string CorAccount
        {
            get => corAccount;
            init
            {
                if (value.Length != 20) throw new Exception($"Свойтсво {nameof(CorAccount)} состоять из 20 цифр.");

                corAccount = value;
            }
        }
        public decimal Balance
        {
            get => balance;
            private set
            {
                if (value < 0) throw new Exception($"Свойтсво {nameof(Balance)} должно быть неотрицательным.");

                balance = value;
            }
        }              
        public decimal FrozenBalance
        {
            get => frozenBalance;
            private set
            {
                if (value < 0) throw new Exception($"Свойтсво {nameof(FrozenBalance)} должно быть неотрицательным.");

                frozenBalance = value;
            }
        }

        // Возможно ли сюда пополнить amount (target)
        public virtual bool CanDeposit(decimal amount)
        {
            return amount > 0 && Status == AccountStatus.Active;
        }

        // Возможно ли от сюда оплатить amount (source)
        public virtual bool PossibleToWithdraw(decimal amount)
        {
            return amount > 0 && Status == AccountStatus.Active && Balance >= amount;
        }

        public abstract BasePrepareTransfer PrepareTransfer(decimal amount, ITarget target);
        public abstract Task Transfer(BasePrepareTransfer preview);

        public abstract BasePreparePay PreparePay(decimal amount, ITarget target);
        public abstract Task Pay(BasePreparePay preview);

        public abstract BasePrepareReplenish PrepareReplenishBalance(decimal amount, ISource source);
        public abstract Task ReplenishBalance(BasePrepareReplenish preview);
    }
    #endregion

    #region PaymentAccountNaturalPerson (Расчетный счет для физ. лиц)
    public class PaymentAccountNaturalPerson : PaymentAccount
    {



        #region Перевод денег
        public override BasePrepareTransfer PrepareTransfer(decimal amount, ITarget target)
        {
            bool withdraw = PossibleToWithdraw(amount);
            bool canDeposit = target.CanDeposit(amount);

            if (withdraw && canDeposit)
            {
                decimal newBalance = Balance - amount;

                return new PaymountAccountPrepareTransfer(amount, newBalance, target);
            }
            else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
        }

        public override async Task Transfer(BasePrepareTransfer preview)
        {
            if (preview is not PaymountAccountPrepareTransfer)
                throw new ArgumentException("Неверный тип данных для перевода с расчетного счета");             // Защита, если вдруг будет передан неверный тип данных (на всякий случай)

            if (preview.Target is DebitCard debit)
            {
                decimal newBalanceTarget = debit.Balance + preview.Amount;

                bool IsDbUpdate = await DataBase.TransferPaymentToDebitCard(Id, preview.NewBalance, Balance, debit.Id, newBalanceTarget, debit.Balance, debit.BalanceCashback);

                if (IsDbUpdate)
                {
                    Balance = preview.NewBalance;
                    debit.Balance = newBalanceTarget;
                }
                else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
            }

            if (preview.Target is PaymentAccount payment)
            {
                decimal newBalanceTarget = payment.Balance + preview.Amount;

                bool IsDbUpdate = await DataBase.TransferPaymentToPayment(Id, preview.NewBalance, Balance, payment.Id, newBalanceTarget, payment.Balance);

                if (IsDbUpdate)
                {
                    Balance = preview.NewBalance;
                    payment.Balance = newBalanceTarget;
                }
                else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
            }
        }
        #endregion

        #region Оплата
        public override BasePreparePay PreparePay(decimal amount, ITarget target)
        {
            bool withdraw = PossibleToWithdraw(amount);
            bool candeposit = target.CanDeposit(amount);

            if (withdraw && candeposit)
            {
                decimal newBalance = Balance - amount;

                return new PaymountAccountPreparePay(amount, newBalance, target);
            }
            else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
        }

        public override async Task Pay(BasePreparePay preview)
        {
            if (preview is PaymountAccountPreparePay paymountPreview)
            {
                if (paymountPreview.Target is PaymentAccount target)
                {
                    decimal newBalanceTarget = target.Balance + paymountPreview.Amount;

                    bool IsDbUpdate = await DataBase.PayPaymentToPaymentAccount(Id, paymountPreview.NewBalanceSource, Balance, target.Id, newBalanceTarget, target.Balance);

                    if (IsDbUpdate)
                    {
                        Balance = paymountPreview.NewBalanceSource;
                        target.Balance = newBalanceTarget;
                    }
                    else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
                }
            }
            else throw new ArgumentException("Неверный тип данных для оплаты дебетовой картой.");
        }
        #endregion

        #region Пополнение баланса (ПОКА НЕДОСТУПНО)
        public override BasePrepareReplenish PrepareReplenishBalance(decimal amount, ISource source)
        {
            throw new NotImplementedException("Временно недоустпуно.");
        }
        public override async Task ReplenishBalance(BasePrepareReplenish preview)
        {

        }
        #endregion
    }
    #endregion

    #region PaymentAccountLegalType (Расчетный счет для юр. лиц)
    public class PaymentAccountLegalType : PaymentAccount, ICashbackTarget
    {
        internal double cashbackRate;
        internal decimal minCashbackAmount;

        public double CashbackRate
        {
            get => cashbackRate;
            private set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(CashbackRate), "Свойство должно быть неотрицательным.");

                cashbackRate = value;
            }
        }
        public decimal MinCashbackAmount
        {
            get => minCashbackAmount;
            private set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(MinCashbackAmount), "Свойство должно быть неотрицательным.");

                minCashbackAmount = value;
            }
        }


        public override BasePrepareTransfer PrepareTransfer(decimal amount, ITarget target)
        {
            throw new NotImplementedException("Пока недоступно");
        }
        public override async Task Transfer(BasePrepareTransfer preview)
        {
            throw new NotImplementedException("Пока недоступно");
        }

        public override BasePreparePay PreparePay(decimal amount, ITarget target)
        {
            throw new NotImplementedException("Пока недоступно");
        }

        public override async Task Pay(BasePreparePay preview)
        {
            throw new NotImplementedException("Пока недоступно");
        }

        public override BasePrepareReplenish PrepareReplenishBalance(decimal amount, ISource source)
        {
            throw new NotImplementedException("Пока недоступно");
        }
        public override async Task ReplenishBalance(BasePrepareReplenish preview)
        {
            throw new NotImplementedException("Пока недоступно");
        }
    }
    #endregion

    #region Каталог для оплаты
    public interface IPayCatalog
    {
        public int Id {  get; }
        public string Name { get; }
        public PaymentCategories CategoryType { get; }
    }

    public class PayCategories(int id, string name) : IPayCatalog
    {
        public int Id { get; } = id;        
        public string Name { get; } = name;
        public PaymentCategories CategoryType { get; } = (PaymentCategories)id;
    }

    public class PayCatalog(int id, int categories, int keyDraw, string name, PaymentAccount paymentAccount, string supportText) : IPayCatalog
    {
        public int Id { get; } = id;
        public PaymentCategories CategoryType { get; } = (PaymentCategories)categories;
        public int KeyDraw { get; } = keyDraw;
        public string Name { get; } = name;
        public PaymentAccount PaymentAccount { get; } = paymentAccount;
        public string SupportText { get; } = supportText;
    }
    #endregion

    #region Чек для оплаты
    public class ReceiptItem(string productName, decimal price, int quantity, decimal cashbackRate)
    {
        public string ProductName { get; } = productName;               // Наименование товара
        public decimal Price { get; } = price;                          // Цена за единицу товара
        public int Quantity { get; } = quantity;                        // Количество
        public decimal CashbackRate { get; } = cashbackRate;            // Индивидуальный кешбек

        public decimal TotalPrice => Price * Quantity;
    }
    #endregion






    #region Request (НЕ ТРОГАТЬ)
    /*
    // Класс для отображения данных запроса Клиента
    public class Request(int id, int type, string cardNumber, int typeCard, DateTime timestamp, decimal newDeposit)
    {
        public int Id = id;
        public TypeRequest Type = (TypeRequest)type;
        public string CardNumber = cardNumber;
        public TypeCard TypeCard = (TypeCard)typeCard;
        public DateTime Timestamp  = timestamp;
        public decimal NewDeposit = newDeposit;
    }

    // Класс для панели Администратора (запросы, которые необходимо рассмотреть)
    public class RequestAdmin(int id, int type, string cardNumber, int typeCard, DateTime timestamp, decimal newDeposit, int clientId,
                        string message, int idCard) : Request(id, type, cardNumber, typeCard, timestamp, newDeposit)
    {
        public int ClientId = clientId;
        public string Message = message;
        public int IdCard = idCard;
    }

    // Класс для панели Администратора (полные данные о запросе (если администратору необходимо првоерить кто дал ответ, когда и т.д.))
    public class RequestAdminFull(int id, int type, string cardNumber, int typeCard, DateTime timestamp, decimal newDeposit, int clientId,
                        string message, int idCard, string answer, string comment, int adminAnswer, DateTime dateAnswer, int done) : Request(id, type, cardNumber, typeCard, timestamp, newDeposit)
    {
        // АвтоСвойства (Auto-Properties)
        public int ClientId = clientId;
        public string Message = message;
        public int IdCard = idCard;
        public string Answer = answer;
        public string Comment = comment;
        public int AdminAnswer = adminAnswer;
        public DateTime DateAnswer = dateAnswer;
        public int Done = done;
    }
    */
    #endregion
}