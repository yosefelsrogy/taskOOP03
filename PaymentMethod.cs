using System;
using System.Collections.Generic;
using System.Text;

namespace taskOOP03
{
    internal class PaymentMethod
    {
        // var
      


        // constructor

        public PaymentMethod() { }


        public PaymentMethod(decimal IntialBalance)
        {
            Balance = IntialBalance;
        }


        //properties

        public decimal Balance { get; protected set; }

        //methods

        public virtual bool Charge(decimal amount) {
            if (amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"current Balance: {Balance}";
        }
    }
}
