using BankAPI.DAL;
using BankAPI.Models;
using BankAPI.Services.Interfaces;
using BankAPI.Utils;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace BankAPI.Services.Implementations
{
    public class TransactionService : ITransactionService
    {
        // This service will handle all transaction-related operations.
        private BankingDbContext? _dbContext;
        ILogger<TransactionService> _logger;
        private AppSettings _settings;
        private static string _OurBankSettlementAccount;
        private readonly IAccountService _accountService;
        public TransactionService(BankingDbContext dbContext, ILogger<TransactionService> logger, IOptions<AppSettings> settings,
            IAccountService accountService)
        {
            _dbContext = dbContext;
            _logger = logger;
            _settings = settings.Value;
            _OurBankSettlementAccount = _settings.OurBankSettlementAccount;
            _accountService = accountService;
        }
        public Response CreateNewTransaction(Transaction transaction)
        {
            Response response = new Response();
            _dbContext.Transactions.Add(transaction);
            _dbContext.SaveChanges();
            response.ResponseCode = "00"; // success code
            response.ResponseMessage = "Transaction created successfully";
            response.Data = null!;

            return response;
        }

        public Response FindTransactionByDate(DateTime date)
        {
            Response response = new Response();
            var transactions = _dbContext.Transactions.Where(t => t.TransactionDate == date).ToList();
            response.ResponseCode = "00"; // success code
            response.ResponseMessage = "Transaction found";
            response.Data = null!;
            return response;
        }

        public Response MakeDeposit(string AccountNumber, decimal Amount, string TransactionPin)
        {
            // make deposit
            Response response = new Response();
            Account sourceAccount;
            Account destinationAccount;
            Transaction transaction = new Transaction();
            // first, check that the user-account owner is valid
            // authenticate in UserService, so inject IUserService
            var authUser = _accountService.Authenticate(AccountNumber, TransactionPin);
            if (authUser == null) throw new ApplicationException("Invalid credentials");

            // validation passes
            try
            {
                // for deposit, bankSettlementAccount is the source giving money to the user account
                sourceAccount = _accountService.GetByAccountNumber(_OurBankSettlementAccount);
                destinationAccount = _accountService.GetByAccountNumber(AccountNumber);

                // update their account balances
                sourceAccount.CurrentAccountBalance -= Amount;
                destinationAccount.CurrentAccountBalance += Amount;

                //check if it's updated
                if ((_dbContext.Entry(sourceAccount).State == Microsoft.EntityFrameworkCore.EntityState.Modified)
                    && (_dbContext.Entry(destinationAccount).State == Microsoft.EntityFrameworkCore.EntityState.Modified))
                {
                    // transaction is successfull
                    transaction.TransactionStatus = TranStatus.Success;
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Transaction Successful!";
                    response.Data = null!;
                }

                else
                {
                    // transaction is unsuccessful
                    transaction.TransactionStatus = TranStatus.Failed;
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Transaction Failed!";
                    response.Data = null!;
                }
            }

            catch (Exception ex)
            {

                _logger.LogError($"AN ERROR OCCURED... => {ex.Message}");
            }

            // set other properties of transaction
            transaction.TransactionType = TranType.Deposit;
            transaction.TransactionSourceAccount = _OurBankSettlementAccount;
            transaction.TransactionDestinationAccount = AccountNumber;
            transaction.TransactionAmount = Amount;
            transaction.TransactionDate = DateTime.UtcNow;
            transaction.TransactionParticulars = $"NEW TRANSACTION FROM SOURCE => {JsonConvert.SerializeObject
                (transaction.TransactionSourceAccount)} TO DESTINATION ACCOUNT => {JsonConvert.SerializeObject
                (transaction.TransactionDestinationAccount)} ON DATE => {transaction.TransactionDate} FOR AMOUNT => {JsonConvert.SerializeObject
                (transaction.TransactionAmount)} TRANSACTION TYPE => {(transaction.TransactionType)} TRANSACTION STATUS => {(transaction.TransactionStatus)}";

            // commit to db
            _dbContext.Transactions.Add(transaction);
            _dbContext.SaveChanges();
            return response;

        }




        public Response MakeFundsTransfer(string FromAccount, string ToAccount, decimal Amount, string TransactionPin)
        {
            // make withdrawal
            Response response = new Response();
            Account sourceAccount;
            Account destinationAccount;
            Transaction transaction = new Transaction();
            // first, check that the user-account owner is valid
            // authenticate in UserService, so inject IUserService
            var authUser = _accountService.Authenticate(FromAccount, TransactionPin);
            if (authUser == null) throw new ApplicationException("Invalid credentials");

            // validation passes
            try
            {
                // for withdrawal, bankSettlementAccount is the destination getting money from the user account
                sourceAccount = _accountService.GetByAccountNumber(FromAccount);
                destinationAccount = _accountService.GetByAccountNumber(ToAccount);

                // update their account balances
                sourceAccount.CurrentAccountBalance -= Amount;
                destinationAccount.CurrentAccountBalance += Amount;

                //check if it's updated
                if ((_dbContext.Entry(sourceAccount).State == Microsoft.EntityFrameworkCore.EntityState.Modified)
                    && (_dbContext.Entry(destinationAccount).State == Microsoft.EntityFrameworkCore.EntityState.Modified))
                {
                    // transaction is successfull
                    transaction.TransactionStatus = TranStatus.Success;
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Transaction Successful!";
                    response.Data = null!;
                }

                else
                {
                    // transaction is unsuccessful
                    transaction.TransactionStatus = TranStatus.Failed;
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Transaction Failed!";
                    response.Data = null!;
                }
            }

            catch (Exception ex)
            {

                _logger.LogError($"AN ERROR OCCURED... => {ex.Message}");
            }

            // set other properties of transaction
            transaction.TransactionType = TranType.Transfer;
            transaction.TransactionSourceAccount = FromAccount;
            transaction.TransactionDestinationAccount = ToAccount;
            transaction.TransactionAmount = Amount;
            transaction.TransactionDate = DateTime.UtcNow;
            transaction.TransactionParticulars = $"NEW TRANSACTION FROM SOURCE => {JsonConvert.SerializeObject
                (transaction.TransactionSourceAccount)} TO DESTINATION ACCOUNT => {JsonConvert.SerializeObject
                (transaction.TransactionDestinationAccount)} ON DATE => {transaction.TransactionDate} FOR AMOUNT => {JsonConvert.SerializeObject
                (transaction.TransactionAmount)} TRANSACTION TYPE => {(transaction.TransactionType)} TRANSACTION STATUS => {(transaction.TransactionStatus)}";

            // commit to db
            _dbContext.Transactions.Add(transaction);
            _dbContext.SaveChanges();
            return response;
        }

        public Response MakeWithdrawal(string AccountNumber, decimal Amount, string TransactionPin)
        {
            // make withdrawal
            Response response = new Response();
            Account sourceAccount;
            Account destinationAccount;
            Transaction transaction = new Transaction();
            // first, check that the user-account owner is valid
            // authenticate in UserService, so inject IUserService
            var authUser = _accountService.Authenticate(AccountNumber, TransactionPin);
            if (authUser == null) throw new ApplicationException("Invalid credentials");

            // validation passes
            try
            {
                // for withdrawal, bankSettlementAccount is the destination getting money from the user account
                sourceAccount = _accountService.GetByAccountNumber(AccountNumber);
                destinationAccount = _accountService.GetByAccountNumber(_OurBankSettlementAccount);

                // update their account balances
                sourceAccount.CurrentAccountBalance -= Amount;
                destinationAccount.CurrentAccountBalance += Amount;

                //check if it's updated
                if ((_dbContext.Entry(sourceAccount).State == Microsoft.EntityFrameworkCore.EntityState.Modified)
                    && (_dbContext.Entry(destinationAccount).State == Microsoft.EntityFrameworkCore.EntityState.Modified))
                {
                    // transaction is successfull
                    transaction.TransactionStatus = TranStatus.Success;
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Transaction Successful!";
                    response.Data = null!;
                }

                else
                {
                    // transaction is unsuccessful
                    transaction.TransactionStatus = TranStatus.Failed;
                    response.ResponseCode = "00";
                    response.ResponseMessage = "Transaction Failed!";
                    response.Data = null!;
                }
            }

            catch (Exception ex)
            {

                _logger.LogError($"AN ERROR OCCURED... => {ex.Message}");
            }

            // set other properties of transaction
            transaction.TransactionType = TranType.Withdrawal;
            transaction.TransactionSourceAccount = AccountNumber;
            transaction.TransactionDestinationAccount = _OurBankSettlementAccount;
            transaction.TransactionAmount = Amount;
            transaction.TransactionDate = DateTime.UtcNow;
            transaction.TransactionParticulars = $"NEW TRANSACTION FROM SOURCE => {JsonConvert.SerializeObject
                (transaction.TransactionSourceAccount)} TO DESTINATION ACCOUNT => {JsonConvert.SerializeObject
                (transaction.TransactionDestinationAccount)} ON DATE => {transaction.TransactionDate} FOR AMOUNT => {JsonConvert.SerializeObject
                (transaction.TransactionAmount)} TRANSACTION TYPE => {(transaction.TransactionType)} TRANSACTION STATUS => {(transaction.TransactionStatus)}";

            // commit to db
            _dbContext.Transactions.Add(transaction);
            _dbContext.SaveChanges();
            return response;
        }
    }
}
