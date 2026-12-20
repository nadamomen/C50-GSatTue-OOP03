using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class Driver
    {
        string _DriverId;
        string _FullName;
        string _PhoneNumber;
        public string DriverId
        {
            get
            {
                return _DriverId;
            }
            set
            {
                _DriverId = value;
            }
        }
        public string FullName
        {
            get
            {
                return _FullName;
            }
            set
            {
                _FullName = value;
            }
        }
        public string PhoneNumber
        {
            get
            {
                return _PhoneNumber;
            }
            set
            {
                _PhoneNumber = value;
            }
        }

    }
}
