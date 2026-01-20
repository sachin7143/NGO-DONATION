using System;
using Com.Wipro.NGO.Bean;
using Com.Wipro.NGO.Dao;
using Com.Wipro.NGO.Util;

namespace Com.Wipro.NGO.Service
{
    public class NGOMain
    {
        public string viewNGO(string ngoID)
        {
            NGODAO dao = new NGODAO();

            if (dao.validateNGO(ngoID))
            {
                return "NGO DETAILS FOUND";
            }
            else
            {
                return "INVALID NGO ID";
            }
        }

        public string donate(DonationBean donationBean)
        {
            try
            {
                if (donationBean == null)
                {
                    return "INVALID";
                }

                NGODAO dao = new NGODAO();

                if (!dao.validateNGO(donationBean.NGOID))
                {
                    return "INVALID NGO ID";
                }

                if (donationBean.DonationAmount <= 0)
                {
                    throw new InvalidDonationAmountException();
                }

                bool result = dao.donate(donationBean);

                if (result)
                {
                    return "SUCCESS";
                }
                else
                {
                    return "DONATION FAILED";
                }
            }
            catch (InvalidDonationAmountException ex)
            {
                return ex.ToString();
            }
        }

        public static void Main(string[] args)
        {
            NGOMain ngoMain = new NGOMain();

            // Test Case 1: View NGO (Valid)
            Console.WriteLine(ngoMain.viewNGO("N101"));

            // Test Case 2: Make Donation (Valid)
            DonationBean d1 = new DonationBean();
            d1.NGOID = "N101";
            d1.DonorName = "Kumar";
            d1.DonationAmount = 5000;
            d1.DonationDate = DateTime.Now;
            Console.WriteLine(ngoMain.donate(d1));

            // Test Case 3: Invalid Donation Amount
            DonationBean d2 = new DonationBean();
            d2.NGOID = "N102";
            d2.DonorName = "Anitha";
            d2.DonationAmount = -100;
            Console.WriteLine(ngoMain.donate(d2));

            // Test Case 4: Invalid NGO ID
            Console.WriteLine(ngoMain.viewNGO("N999"));

            // Test Case 5: Null Donation
            Console.WriteLine(ngoMain.donate(null));

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}