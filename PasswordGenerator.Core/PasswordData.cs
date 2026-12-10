using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordGenerator.Core
{
    public class PasswordData
    {
        public int Id
        {
            get; set;
        }
        public string SiteName
        {
            get; set;
        }
        public string Username
        {
            get; set;
        }
        public EncryptedData EncryptedPassword
        {
            get; set;
        }
        public string? Notes
        {
            get; set;
        }
    }
}
