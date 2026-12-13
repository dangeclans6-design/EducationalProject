using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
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
    }
    #endregion

    #region ITarget
    public interface ITarget : IName
    {
        bool CanDeposit(decimal amount);                                                   // Проверка для target-объекта       
    }
    #endregion

    #region IPay
    public interface IReplenishBalance : ITarget
    {
        BasePrepareReplenish PrepareReplenishBalance(decimal amount, ISource source);      // Проверка перед пополнением баланса
        Task ReplenishBalance(BasePrepareReplenish preview);                               // Пополнить баланс карты
    }
    #endregion

    #region IPay
    public interface IPay : ISource
    {
        BasePreparePay PreparePay(decimal amount, ITarget target);            // Проверка перед оплатой
        Task Pay(BasePreparePay preview);                                     // Оплата
    }
    #endregion

    #region ITransfer
    public interface ITransfer : ISource
    {
        BasePrepareTransfer PrepareTransfer(decimal amount, ITarget target);          // Проверка перед перевовдом
        Task Transfer(BasePrepareTransfer preview);                                   // Перевести
    }
    #endregion

    #region ICashback
    public interface ICashbackTarget
    {
        decimal CashbackRate { get; }                                  // Общий кешбек объекта на всю сумму оплаты (онлайн магазина, продуктового магазина и т.д.)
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
    public abstract class BankCard : ITransfer, ITarget
    {
        private PaymentAccountNaturalPerson paymentAccountCard;
        private string cardNumber;

        public int Id { get; init; }
        public int ClientId { get; init; }
        public DateTime CreateAt { get; init; }
        public DateTime? CloseAt { get; init; }                              // Дата закрытия карты (может быть NULL)
        public CardStatus Status { get; private set; }
        public string Reason { get; private set; }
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


        // Измененить Status
        public virtual void SetStatus(CardStatus newStatus)
        {
            if (newStatus == Status)
                throw new ArgumentException("Ошибка: новый статус совпадает с текущим.");

            if (newStatus == CardStatus.Active)
                Reason = null;

            Status = newStatus;
        }

        // Измененить Reason
        public virtual void SetReason(string newReason)
        {
            TryReg.TryString(newReason, 5, 100);
            Reason = newReason;
        }

        public virtual bool PossibleToWithdraw(decimal amount)
        {
            return amount > 0 && Status == CardStatus.Active && PaymentAccountCard.Status == AccountStatus.Active;
        }
        public virtual bool CanDeposit(decimal amount)
        {
            return amount > 0 && Status == CardStatus.Active && PaymentAccountCard.Status == AccountStatus.Active;
        }

        protected static PaymentAccountNaturalPerson ExtractNaturalAccount(object obj) => obj switch
        {
            PaymentAccountNaturalPerson account => account,
            BankCard card => card.PaymentAccountCard,
            _ => throw new ArgumentException("Операция поддерживается только для счетов и карт физических лиц.")
        };
    }
    #endregion

    #region Debit Card
    public class DebitCard : BankCard, IReplenishBalance, IPay, ICashbackCard
    {
        public override string Name => $"Дебетовая карта *{CardNumber[12..]}";
        public decimal LimitBalance { get; } = 6000000;
        public decimal LimitCashback { get; } = 400000;
        public decimal BalanceCashback { get; private set; }
        public decimal MinCashbackAmount { get; private set; }
        public bool IsCashbackEnabled { get; private set; }


        // Изменить BalanceCashback
        public void SetBalanceCashback(decimal newBalanceCashback)
        {
            if (newBalanceCashback < 0 || newBalanceCashback > LimitCashback)
                throw new ArgumentOutOfRangeException($"Свойство {nameof(LimitCashback)} должно быть неотрицательным и меньше {LimitCashback}.");

            BalanceCashback = newBalanceCashback;
        }

        // Изменить MinCashbackAmount
        public void SetMinCashbackAmount(decimal newMinCashbackAmount)
        {
            if (newMinCashbackAmount < 0)
                throw new ArgumentOutOfRangeException($"Свойство {nameof(MinCashbackAmount)} должно быть неотрицательным.");

            MinCashbackAmount = newMinCashbackAmount;
        }

        // Изменить IsCashbackEnabled
        public void SetIsCashbackEnabled(bool newCashbackEnabled)
        {
            IsCashbackEnabled = newCashbackEnabled;
        }            


        public override bool PossibleToWithdraw(decimal amount)
        {
            return base.PossibleToWithdraw(amount) && Balance >= amount;
        }
        public override bool CanDeposit(decimal amount)
        {
            return base.CanDeposit(amount) && (Balance + amount <= LimitBalance);
        }        


        #region Оплата
        private (decimal cashbackAmount, decimal newBalanceCashback, CashBackStatus cashbackStatus) CalculateCashback(decimal totalAmount, decimal rawCashback, decimal targetMinCashbackAmount)
        {
            decimal selectMinAmount = Math.Max(targetMinCashbackAmount, MinCashbackAmount);

            if (!IsCashbackEnabled || totalAmount < selectMinAmount || rawCashback == 0)
                return (0m, BalanceCashback, CashBackStatus.NoCashback);

            if (BalanceCashback + rawCashback > LimitCashback)
                return (rawCashback, LimitCashback, CashBackStatus.LimitExceede);

            return (rawCashback, BalanceCashback + rawCashback, CashBackStatus.NormalCashback);
        }

        public override BasePreparePay PreparePay(decimal amount, ITarget target)
        {
            if (target is not PaymentAccountLegalType paymentAccount) throw new Exception("Оплата возможна только на юридический расчетный счет.");

            if (!PossibleToWithdraw(amount) || !target.CanDeposit(amount))
                throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");

            decimal newBalanceSource = PaymentAccountCard.Balance - amount;
            decimal newBalanceTarget = paymentAccount.Balance + amount;

            decimal rawCashback = amount * (paymentAccount.CashbackRate / 100);

            var (cashbackAmount, newBalanceCashback, cashbackStatus) = CalculateCashback(amount, rawCashback, paymentAccount.MinCashbackAmount);

            #region Объект возврата
            var outDebitCardPreparePay = new DebitCardPreparePay
            {
                TotalAmount = amount,
                NewBalanceSource = newBalanceSource,
                IdSource = PaymentAccountCard.Id,
                CurrentBalanceSource = PaymentAccountCard.Balance,
                CurrentBalanceCashback = BalanceCashback,
                CashbackAmount = cashbackAmount,
                NewBalanceCashback = newBalanceCashback,
                CashbackStatus = cashbackStatus,
                NewBalanceTarget = newBalanceTarget,
                CurrentBalanceTarget = paymentAccount.Balance,
                IdTarget = paymentAccount.Id,
                IdCard = Id
            };
            #endregion

            return outDebitCardPreparePay;
        }

        public BasePreparePay PreparePay(IEnumerable<ReceiptItem> items, ITarget target)
        {
            ArgumentNullException.ThrowIfNull(items);

            if (target is not PaymentAccountLegalType paymentAccount) throw new Exception("Оплата возможна только на юридический расчетный счет.");            

            decimal totalAmount = items.Sum(elem => elem.TotalPrice);

            if (!PossibleToWithdraw(totalAmount) || !target.CanDeposit(totalAmount))
                throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");

            decimal newBalanceSource = Balance - totalAmount;
            decimal newBalanceTarget = paymentAccount.Balance + totalAmount;

            decimal rawCashback = items.Sum(elem =>
            {
                decimal selectCashbackRate = Math.Max(paymentAccount.CashbackRate, elem.CashbackRate);
                return elem.TotalPrice * (selectCashbackRate / 100);
            });

            var (cashbackAmount, newBalanceCashback, cashbackStatus) = CalculateCashback(totalAmount, rawCashback, paymentAccount.MinCashbackAmount);

            #region Объект возврата
            var outDebitCardPreparePay = new DebitCardPreparePay
            {
                TotalAmount = totalAmount,
                NewBalanceSource = newBalanceSource,
                IdSource = PaymentAccountCard.Id,
                CurrentBalanceSource = PaymentAccountCard.Balance,
                CurrentBalanceCashback = BalanceCashback,
                CashbackAmount = cashbackAmount,
                NewBalanceCashback = newBalanceCashback,
                CashbackStatus = cashbackStatus,
                NewBalanceTarget = newBalanceTarget,
                CurrentBalanceTarget = paymentAccount.Balance,
                IdTarget = paymentAccount.Id,
                IdCard = Id
            };
            #endregion

            return outDebitCardPreparePay;
        }

        public override async Task Pay(BasePreparePay preview)
        {
            if (preview is not DebitCardPreparePay debitPreview)
                throw new ArgumentException("Неверный тип данных для оплаты с дебетовой карты.");

            bool IsDbUpdate = await DataBase.PayDebitCardToPaymentAccountLegalType(debitPreview);

            if (!IsDbUpdate)
                throw new Exception($"Произошла непредвиденная ошибка!{Environment.NewLine}Пожалуйста, обновите страницу или повторите попытку позже.");

            PaymentAccountCard.SetBalance(preview.NewBalanceSource);
            SetBalanceCashback(debitPreview.NewBalanceCashback);
        }
        #endregion

        #region Пополнить баланс
        public override BasePrepareReplenish PrepareReplenishBalance(decimal amount, ISource source)
        {
            if (!CanDeposit(amount) || !source.PossibleToWithdraw(amount))
                throw new Exception($"Произошла непредвиденная ошибка!{Environment.NewLine}Пожалуйста, обновите страницу или повторите попытку позже.");

            var sourceAccount = ExtractNaturalAccount(source);
            if (sourceAccount.Id == PaymentAccountCard.Id)
                throw new InvalidOperationException("Невозможно пополнить карту с самой себя.");

            decimal newBalanceTarget = PaymentAccountCard.Balance + amount;
            decimal newBalanceSource = sourceAccount.Balance - amount;

            #region Объект возврата
            var outDebitCardPrepareReplenishBalance = new DebitCardPrepareReplenish
            {
                TotalAmount = amount,
                IdTarget = PaymentAccountCard.Id,
                CurrentBalanceTarget = Balance,
                NewBalanceTarget = newBalanceTarget,
                IdSource = sourceAccount.Id,
                CurrentBalanceSource = sourceAccount.Balance,
                NewBalanceSource = newBalanceSource,
                SourceAccount = sourceAccount
            };
            #endregion

            return outDebitCardPrepareReplenishBalance;
        }

        public async override Task ReplenishBalance(BasePrepareReplenish preview)
        {
            if (preview is not DebitCardPrepareReplenish debitPreview)
                throw new ArgumentException("Неверный тип данных для пополнения дебетовой карты.");

            bool IsDbUpdate = await DataBase.ReplenishBalanceDebitCard(debitPreview);

            if (!IsDbUpdate)
                throw new Exception($"Произошла непредвиденная ошибка!{Environment.NewLine}Пожалуйста, обновите страницу или повторите попытку позже.");

            PaymentAccountCard.SetBalance(preview.NewBalanceTarget);
            preview.SourceAccount.SetBalance(preview.NewBalanceSource);
        }
        #endregion

        #region Перевод денег
        public override BasePrepareTransfer PrepareTransfer(decimal amount, ITarget target)
        {
            if (!PossibleToWithdraw(amount) || !target.CanDeposit(amount))
                throw new Exception($"Произошла непредвиденная ошибка!{Environment.NewLine}Пожалуйста, обновите страницу или повторите попытку позже.");

            var targetAccount = ExtractNaturalAccount(target);
            if (targetAccount.Id == PaymentAccountCard.Id)
                throw new InvalidOperationException("Невозможно перевести с карты на саму себя.");

            decimal newBalanceSource = PaymentAccountCard.Balance - amount;
            decimal newBalanceTarget = targetAccount.Balance + amount;

            #region Объект возврата
            var outDebitCardPrepareTransfer = new DebitCardPrepareTransfer
            {
                TotalAmount = amount,
                IdSource = PaymentAccountCard.Id,
                CurrentBalanceSource  = Balance,
                NewBalanceSource = newBalanceSource,
                IdTarget = targetAccount.Id,
                CurrentBalanceTarget = targetAccount.Balance,
                NewBalanceTarget = newBalanceTarget,
                TargetAccount = targetAccount
            };
            #endregion

            return outDebitCardPrepareTransfer;
        }

        public async override Task Transfer(BasePrepareTransfer preview)
        {
            if (preview is not DebitCardPrepareTransfer debitPreview)
                throw new ArgumentException("Неверный тип данных для перевода с дебетовой карты.");

            bool IsDbUpdate = await DataBase.TransferDebitCard(debitPreview);

            if (!IsDbUpdate)
                throw new Exception($"Произошла непредвиденная ошибка!{Environment.NewLine}Пожалуйста, обновите страницу или повторите попытку позже.");

            PaymentAccountCard.SetBalance(preview.NewBalanceSource);
            preview.TargetAccount.SetBalance(preview.NewBalanceTarget);
        }
        #endregion


        // Написать функцию "Забрать кешбек"
    }
    #endregion


    #region PaymentAccount (Расчетный счет)
    public abstract class PaymentAccount : ITarget, ITransfer
    {
        private string accountNumber;                                                   // Номер расчетного счета (20 цифр)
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
        public decimal Balance { get; private set; }
        public decimal FrozenBalance { get; private set; }


        public virtual bool CanDeposit(decimal amount)
        {
            return amount > 0 && Status == AccountStatus.Active;
        }
        public virtual bool PossibleToWithdraw(decimal amount)
        {
            return amount > 0 && Status == AccountStatus.Active && Balance >= amount;
        }


        // Измененить Balance
        public virtual void SetBalance(decimal amount)
        {
            if (amount < 0)
                throw new Exception("Баланс счета не может быть отрицательным!");

            if (Status != AccountStatus.Active)
                throw new Exception("Баланс счета невозможно изменить (счет не активен).");

            Balance = amount;
        }

        // Измененить FrozenBalance
        public virtual void SetFrozenBalance(decimal amount)
        {
            if (amount < 0)
                throw new Exception("Замороженный баланс счета не может быть отрицательным!");

            FrozenBalance = amount;
        }

        // Измененить Status
        public virtual void SetStatus(AccountStatus newStatus)
        {
            if (newStatus == Status)
                throw new ArgumentException("Ошибка: новый статус совпадает с текущим.");

            if (newStatus == AccountStatus.Active)
                Reason = null;

            Status = newStatus;
        }

        // Измененить Reason
        public virtual void SetReason(string newReason)
        {
            TryReg.TryString(newReason, 5, 100);
            Reason = newReason;
        }

        protected static PaymentAccountNaturalPerson ExtractNaturalAccount(object obj) => obj switch
        {
            PaymentAccountNaturalPerson account => account,
            BankCard card => card.PaymentAccountCard,
            _ => throw new ArgumentException("Операция поддерживается только для счетов и карт физических лиц.")
        };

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
                    decimal newBalanceTarget = target.Balance + paymountPreview.TotalAmount;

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
                decimal newBalanceTarget = debit.Balance + preview.TotalAmount;

                bool IsDbUpdate = await DataBase.TransferPaymentToDebitCard(Id, preview.NewBalanceSource, Balance, debit.Id, newBalanceTarget, debit.Balance, debit.BalanceCashback);

                if (IsDbUpdate)
                {
                    Balance = preview.NewBalanceSource;
                    debit.Balance = newBalanceTarget;
                }
                else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
            }

            if (preview.Target is PaymentAccount payment)
            {
                decimal newBalanceTarget = payment.Balance + preview.TotalAmount;

                bool IsDbUpdate = await DataBase.TransferPaymentToPayment(Id, preview.NewBalanceSource, Balance, payment.Id, newBalanceTarget, payment.Balance);

                if (IsDbUpdate)
                {
                    Balance = preview.NewBalanceSource;
                    payment.Balance = newBalanceTarget;
                }
                else throw new Exception($"Произошла непредвиденная ошибка!\nПожалуйста, обновите страницу или повторите попытку позже.");
            }
        }
        #endregion        
    }
    #endregion

    #region PaymentAccountLegalType (Расчетный счет для юр. лиц)
    public class PaymentAccountLegalType : PaymentAccount, ICashbackTarget
    {
        internal decimal cashbackRate;
        internal decimal minCashbackAmount;

        public decimal CashbackRate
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
    public class ReceiptItem
    {
        public string ProductName { get; init; }                     // Наименование товара
        public decimal Price { get; init; }                          // Цена за единицу товара
        public int Quantity { get; init; }                           // Количество
        public decimal CashbackRate { get; init; }                    // Индивидуальный кешбек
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