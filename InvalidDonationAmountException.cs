using System;

namespace Com.Wipro.NGO.Util
{
    public class InvalidDonationAmountException : Exception
    {
        public override string ToString()
        {
            return "INVALID DONATION AMOUNT";
        }
    }
}