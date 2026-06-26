using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoidLib2
{
    public class BassException : Exception
    {
        public int ErrorCode { get; }

        public BassException(int errorCode) : base(NativeBass.GetErrorMessage(errorCode))
        {
            ErrorCode = errorCode;
        }

        public override string Message => NativeBass.GetErrorMessage(ErrorCode);
    }
}
