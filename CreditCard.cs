using System;
using System.Collections.Generic;
using System.Text;

namespace taskOOP03
{
    internal class CreditCard : PaymentMethod
    {
        private decimal limit;
        //constractor
        public CreditCard() { }
        public CreditCard(decimal limit , decimal InitialBalance) :base(InitialBalance) 
        {
            Limit = limit;
        }

        //prop
        public decimal Limit { get; set; }

        //methods
        public override bool Charge(decimal amount)
        {
            if ((Balance + Limit) >= amount)
            {
                Balance -= amount;
                return true;
            }
         
            return false ;
        }

    }
}
