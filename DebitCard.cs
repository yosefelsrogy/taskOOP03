using System;
using System.Collections.Generic;
using System.Text;

namespace taskOOP03
{
    internal class DebitCard : PaymentMethod
    {
        public DebitCard(decimal intialBalance) : base(intialBalance)
        {
        }
    }
}
