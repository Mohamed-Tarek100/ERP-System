using ERP.Application.Common.Interfaces;
using PhoneNumbers;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP.Infrastructure.Services
{
    public class PhoneValidatorService : IPhoneValidator
    {
        private static readonly PhoneNumberUtil _util = PhoneNumberUtil.GetInstance();
        public bool IsValid(string phone, string defaultRegion = "EG")
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            try
            {
                var number = _util.Parse(phone, defaultRegion);
                return _util.IsValidNumber(number);
            }
            catch (NumberParseException)
            {
                return false;
            }
        }
        

        public string? ToE164(string phone, string defaultRegion = "EG")
        {
            if (!IsValid(phone, defaultRegion))   
                return null;

            var number = _util.Parse(phone, defaultRegion);   
            return _util.Format(number, PhoneNumberFormat.E164);
        }
    }
}
