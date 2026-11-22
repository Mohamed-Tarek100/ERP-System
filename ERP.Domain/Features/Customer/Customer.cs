using ERP.Domain.Common;
using ERP.Domain.Features.Employee;
using ERP.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;

namespace ERP.Domain.Features.Customer
{
    public class Customer :AuditableEntity
    {
        public bool IsDeleted { get; private set; } = false;    
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public string Address { get; private set; }
        public string City { get; private set; }
        public string Country { get; private set; }
        public string TaxId { get; private set; }


        private static readonly Regex PhoneRegex =
    new(@"^\+20(10|11|12|15)\d{8}$", RegexOptions.Compiled);

        // for ef core 

        private Customer()
        {
            
        }

        private Customer(Guid id, string name,string email,string phone,string address,string city,string country,string taxid):base(id)
        {
            Name = name;
            Email = email;
            Phone = phone;
            Address = address;
            City = city;
            Country = country;
            TaxId = taxid;

        }

        public static  Result<Customer> Create(Guid id,string name, string email, string phone, string address, string city, string country, string taxid)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                return CustomerError.FirstNameRequired;
            }
            if(string.IsNullOrWhiteSpace(email))
            {
                return CustomerError.EmailRequired;
            }
            try
            {
                _ = new MailAddress(email);
            }
            catch
            {
                return EmployeeError.InvlaidEmail;
            }

            if(string.IsNullOrWhiteSpace(phone))
            {
                return EmployeeError.PhoneRequired;
            }

            if (!PhoneRegex.IsMatch(phone))
                return CustomerError.InvalidPhone;

            if(string.IsNullOrWhiteSpace(address))
            {
                return CustomerError.AddressRequired;
            }
            if(string.IsNullOrWhiteSpace(city))
            {
                return CustomerError.CityRequired;
            }
            if(string.IsNullOrWhiteSpace(country))
            {
                return CustomerError.CountryRequired;
            }
            if(string.IsNullOrWhiteSpace(taxid))
            {
                return CustomerError.TaxIdRequired;
            } 

            return new Customer(id,name,email,phone,address,city,country,taxid);

        }

        public Result<Updated> Update(
            string? name,
            string? email,
            string? phone,
            string? address,
            string? city,
            string? country,
            string? taxId)
        {
            if (name is not null)
            {
                if (string.IsNullOrWhiteSpace(name))
                    return CustomerError.FirstNameRequired;

                Name = name;
            }

            if (email is not null)
            {
                if (string.IsNullOrWhiteSpace(email))
                    return CustomerError.EmailRequired;

                Email = email;
            }

            if (phone is not null)
            {
                if (!Regex.IsMatch(phone, @"^\+20(10|11|12|15)\d{8}$"))
                    return CustomerError.InvalidPhone;

                Phone = phone;
            }

            if (address is not null)
                Address = address;

            if (city is not null)
                City = city;

            if (country is not null)
                Country = country;

            if (taxId is not null)
                TaxId = taxId;

            return Result.Result.Updated;
        }

        public void Delete()
        {
            IsDeleted = true;
        }

    }
}
