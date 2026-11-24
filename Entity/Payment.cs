using System;
using System.Text.RegularExpressions;

namespace ParkingGarage.Entity
{
    public class Payment
    {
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
                double.IsInfinity(total) ||
                total < 0)
            {
                throw new ArgumentException(
                    "Total cannot be negative or invalid.");
            }

            this.total = total;
        }

        public string getOption()
        {
            return option;
        }

        public void setOption(string option)
        {
            if (option != "debit" &&
                option != "credit" &&
                option != "applepay")
            {
                throw new ArgumentException(
                    "Must enter a valid payment method.");
            }

            this.option = option;
        }

        public string getWallet()
        {
            return wallet;
        }

        public void setWallet(string wallet)
        {
            if (string.IsNullOrWhiteSpace(wallet) ||
                wallet.Length > 50)
            {
                throw new ArgumentException("Invalid wallet.");
            }

            this.wallet = wallet.Trim();
        }

        public string getPhone()
        {
            return phone;
        }

        public void setPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone) ||
                !Regex.IsMatch(phone, @"^\+?[0-9]{10,15}$"))
            {
                throw new ArgumentException(
                    "Phone number must contain 10 to 15 digits.");
            }

            this.phone = phone;
        }

        public double getHours()
        {
            return hours;
        }

        public void setHours(double hours)
        {
            if (double.IsNaN(hours) ||
                double.IsInfinity(hours) ||
                hours <= 0)
            {
                throw new ArgumentException(
                    "Parking hours must be greater than zero.");
            }

            this.hours = hours;
        }
    }
}
