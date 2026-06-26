namespace VoidLib2
{
    public class BassException : Exception
    {
        public int ErrorCode { get; }
        public string ErrorName { get; }
        public string ErrorDescription { get; }

        public BassException(int errorCode)
            : base($"{NativeBass.GetErrorName(errorCode)} ({errorCode}): {NativeBass.GetErrorMessage(errorCode)}")
        {
            ErrorCode = errorCode;
            ErrorName = NativeBass.GetErrorName(errorCode);
            ErrorDescription = NativeBass.GetErrorMessage(errorCode);
        }
    }
}
