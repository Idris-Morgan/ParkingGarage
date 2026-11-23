
using System;

namespace ParkingGarage.Entity
{
    public class Payment
    {
        // Private Attributes
        private double total;
        private string option;
        private string wallet;
        private string phone;
        private double parkingHours;

        // Constructor
        public Payment(double total, string option,
                       string wallet, string phone, double hours)
        {
            setTotal(total);
            setOption(option);
            setWallet(wallet);
            setPhone(phone);
            setHours(hours);
        }

        // Total
        public double getTotal()
        {
            return total;
        }

        public void setTotal(double total)
        {
            if (double.IsNaN(total) ||
                double.IsInfinity(total) || total < 0)
                throw new ArgumentException(
                    "Total cannot be negative or invalid.");

            this.total = total;
        }

        // Payment Option
        public string getOption()
        {
            return option;
        }

        public void setOption(string option)
        {
            if (option != "debit" &&
                option != "credit" &&
                option != "applepay" &&
                option != "mobilewallet")
                throw new ArgumentException(
                    "Invalid payment option.");

            this.option = option;
        }

        // Wallet
        public string getWallet()
        {
            return wallet;
        }

        public void setWallet(string wallet)
        {
            if (string.IsNullOrWhiteSpace(wallet))
                throw new ArgumentException(
                    "Wallet cannot be empty.");

            this.wallet = wallet;
        }

        // Phone
        public string getPhone()
        {
            return phone;
        }

        public void setPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone) ||
                phone.Length < 10 || phone.Length > 15)
                throw new ArgumentException(
                    "Phone or device ID must be 10 to 15 characters.");

            this.phone = phone;
        }

        // Hours
        public double getHours()
        {
            return parkingHours;
        }

        public void setHours(double hours)
        {
            if (double.IsNaN(hours) ||
                double.IsInfinity(hours) || hours <= 0)
                throw new ArgumentException(
                    "Parking hours must be greater than zero.");

            this.parkingHours = hours;
        }
    }
}
