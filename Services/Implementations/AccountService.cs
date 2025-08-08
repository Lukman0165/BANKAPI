using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using BankAPI.DAL;
using BankAPI.Models;
using BankAPI.Services.Interfaces;
namespace BankAPI.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private BankingDbContext? _dbContext;

        public AccountService(BankingDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public Account Authenticate(string AccountNumber, string Pin)
        {
            // authenticate account i.e does account exists for that number?
            var account = _dbContext.Accounts.Where(x => x.AccountNumberGenerated == AccountNumber).SingleOrDefault();
            if (account == null)
            {
                return null;
            }
            // once account number has been verified, verify pinHash
            if (!VerifyPinHash(Pin, account.PinHash, account.PinSalt))
                return null;

            //authentication passed...
            return account;
        }

        private static bool VerifyPinHash(string Pin, byte[] pinHash, byte[] pinSalt)
        {
            if (string.IsNullOrWhiteSpace(Pin)) throw new ArgumentNullException(("Pin"));

            // let's verify pin
            using (var hmac = new System.Security.Cryptography.HMACSHA512(pinSalt))
            {
                var computedPinHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(Pin));
                for (int i = 0; i < computedPinHash.Length; i++)
                {
                    if (computedPinHash[i] != computedPinHash[i]) return false;
                }
            }
            return true;
            
        }
        public Account Create(Account account, string Pin, string ConfirmPin)
        {
            // this is to create a new account
            if (_dbContext.Accounts.Any(x => x.Email == account.Email)) throw new ApplicationException("An account already" +
                " exists with this email");
            // validate pin
            if (!Pin.Equals(ConfirmPin)) throw new ArgumentException("Pins do not match", "Pins");
            // now that validation passes, let's create the account
            // encrypt the pin first
            byte[] pinHash, pinSalt;
            CreatePinHash(Pin, out pinHash, out pinSalt);

            account.PinHash = pinHash;
            account.PinSalt = pinSalt;

            //add new account to database
            _dbContext.Accounts.Add(account);
            _dbContext.SaveChanges();

            return account;
        }

        private static void CreatePinHash(string Pin, out byte[] pinHash, out byte[] pinSalt)
        {
            using var hmac = new System.Security.Cryptography.HMACSHA512();
            {
                pinSalt = hmac.Key;
                pinHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(Pin));
            }
        }
        


        public void Delete(int Id)
        {
            var account = _dbContext.Accounts.Find(Id);
            if (account != null)
            {
                _dbContext.Remove(account);
                _dbContext.SaveChanges() ;
            }
        }

        public IEnumerable<Account> GetAllAccounts()
        {
            return _dbContext.Accounts.ToList();
        }

        public Account GetById(int Id)
        {
            var account = _dbContext.Accounts.Where(x => x.Id == Id).FirstOrDefault();
            if (account == null) return null;

            return account;
        }

        public Account GetByAccountNumber(string AccountNumber)
        {
            var account = _dbContext.Accounts.Where(x => x.AccountNumberGenerated == AccountNumber).FirstOrDefault();
            if (account == null) return null;

            return account;
        }

        public void Update(Account account, string? Pin = null)
        {
            var accountToBeUpdated = _dbContext.Accounts.Where(x => x.Id == account.Id).SingleOrDefault();
            if (accountToBeUpdated == null) throw new ApplicationException("Account does not exist");
            // if it exists, see if user wants to edit any of his properties

            if (!string.IsNullOrEmpty(account.Email))
            {
                // this means user wants to change is email address
                // check to see if the one he wants isn't taken.
                if (_dbContext.Accounts.Any(x => x.Email == account.Email)) throw new ApplicationException("This email" + account.Email + "already exists.");
                // else, change the email for him#
                accountToBeUpdated.Email = account.Email;
            }

            // repeat in case user wants to change phone number and password.

            if (!string.IsNullOrEmpty(account.PhoneNumber))
            {
                // this means user wants to change his/her phone number
                // check to see if the one he wants isn't taken.
                if (_dbContext.Accounts.Any(x => x.PhoneNumber == account.PhoneNumber)) throw new ApplicationException("This phone number" + account.PhoneNumber + "already exists.");
                // else, change the phone number for him
                accountToBeUpdated.PhoneNumber = account.PhoneNumber;
            }

            if (!string.IsNullOrEmpty(Pin))
            {
                // this means user wants to change his/her password
                // check to see if the one he wants isn't taken.

                byte[] pinHash, pinSalt;
                CreatePinHash(Pin, out pinHash, out pinSalt);

                accountToBeUpdated.PinHash = pinHash;
                accountToBeUpdated.PinSalt = pinSalt;
            }

            accountToBeUpdated.DateLastUpdated = DateTime.Now;

            // persist change to db
            _dbContext.Accounts.Update(accountToBeUpdated);
            _dbContext.SaveChanges();


            }
    }
}
// create automapper mapping for account model so user doesn't see the sensitive details of the account model.