using System;
using System.Data.SqlClient;
using Com.Wipro.NGO.Bean;
using Com.Wipro.NGO.Util;

namespace Com.Wipro.NGO.Dao
{
    public class NGODAO
    {
        public int generateSequenceNumber()
        {
            int sequenceNumber = 0;
            SqlConnection connection = null;

            try
            {
                connection = DBUtil.GetDBConnection();
                connection.Open();

                string query = "SELECT ISNULL(MAX(Donation_ID), 0) + 1 FROM DONATION_TBL";
                SqlCommand command = new SqlCommand(query, connection);

                object result = command.ExecuteScalar();
                sequenceNumber = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating sequence: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return sequenceNumber;
        }

        public bool validateNGO(string ngoID)
        {
            bool isValid = false;
            SqlConnection connection = null;

            try
            {
                connection = DBUtil.GetDBConnection();
                connection.Open();

                string query = "SELECT COUNT(*) FROM NGO_TBL WHERE NGO_ID = @ngoID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ngoID", ngoID);

                int count = (int)command.ExecuteScalar();
                isValid = (count > 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error validating NGO: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return isValid;
        }

        public bool donate(DonationBean donationBean)
        {
            bool isSuccess = false;
            SqlConnection connection = null;

            try
            {
                connection = DBUtil.GetDBConnection();
                connection.Open();

                int donationID = generateSequenceNumber();
                DateTime donationDate = DateTime.Now;

                string query = @"INSERT INTO DONATION_TBL 
                                (Donation_ID, NGO_ID, Donor_Name, Donation_Amount, Donation_Date) 
                                VALUES (@donationID, @ngoID, @donorName, @donationAmount, @donationDate)";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@donationID", donationID);
                command.Parameters.AddWithValue("@ngoID", donationBean.NGOID);
                command.Parameters.AddWithValue("@donorName", donationBean.DonorName);
                command.Parameters.AddWithValue("@donationAmount", donationBean.DonationAmount);
                command.Parameters.AddWithValue("@donationDate", donationDate);

                int rowsAffected = command.ExecuteNonQuery();
                isSuccess = (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error making donation: " + ex.Message);
            }
            finally
            {
                if (connection != null && connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }

            return isSuccess;
        }
    }
}