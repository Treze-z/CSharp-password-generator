using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordGenerator.Core
{
    public class VaultData
    {
        public string KdfAlgorithm
        {
            get; set;
        }
        public byte[] Salt
        {
            get; set;
        }

        public EncryptedData EncryptedDEK
        {
            get; set;
        }

        public int MemorySize
        {
            get; set;
        }

        public int Iterations
        {
            get; set;
        }

        public int DegreeOfParallelism
        {
            get; set;
        }
    }
}
