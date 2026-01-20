using System;

namespace Com.Wipro.NGO.Bean
{
    public class DonationBean
    {
        private int donationID;
        private string ngoID;
        private string donorName;
        private double donationAmount;
        private DateTime donationDate;

        public int DonationID
        {
            get { return donationID; }
            set { donationID = value; }
        }

        public string NGOID
        {
            get { return ngoID; }
            set { ngoID = value; }
        }

        public string DonorName
        {
            get { return donorName; }
            set { donorName = value; }
        }

        public double DonationAmount
        {
            get { return donationAmount; }
            set { donationAmount = value; }
        }

        public DateTime DonationDate
        {
            get { return donationDate; }
            set { donationDate = value; }
        }
    }
}