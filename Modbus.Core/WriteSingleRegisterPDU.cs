namespace Modbus.Core
{
    public static class WriteSingleRegisterPDU
    {
        public static WriteSingleRegisterRequest Request(UInt16 address, Int16 value)
        {
            return new WriteSingleRegisterRequest(address, value);
        }

        public static WriteSingleRegisterRequest Request(PDU requestPDU)
        {
            if (requestPDU.FunctionCode != ModbusFunctionCode.PresetSingleRegister)
            {
                throw new ArgumentException("Invalid function code for WriteSingleRegister");
            }

            var bytes = requestPDU.GetBytes().ToArray();
            if (bytes.Count() != 5)
            {
                throw new ArgumentException("Invalid byte count for WriteSingleRegister request PDU");
            }

            UInt16 address = UInt16Extensions.FromBytes(bytes[1], bytes[2]);
            Int16 value = Int16Extensions.FromBytes(bytes[3], bytes[4]);
            return new WriteSingleRegisterRequest(address, value);
        }

        public class WriteSingleRegisterRequest : PDU
        {
            public UInt16 Address { get; private set; }
            public Int16 Value { get; private set; }

            internal WriteSingleRegisterRequest(UInt16 address, Int16 value)
                : base(ModbusFunctionCode.PresetSingleRegister)
            {
                Address = address;
                Value = value;
                Data = new byte[]
                {
                    address.HighByte(),
                    address.LowByte(),
                    value.HighByte(),
                    value.LowByte()
                };
            }
        }

        public static WriteSingleRegisterValidResponse ValidResponse(UInt16 address, Int16 value)
        {
            return new WriteSingleRegisterValidResponse(address, value);
        }

        public static WriteSingleRegisterValidResponse ValidResponse(PDU responsePDU)
        {
            if (responsePDU.FunctionCode != ModbusFunctionCode.PresetSingleRegister)
            {
                throw new ArgumentException("Invalid function code for WriteSingleRegister response");
            }

            var bytes = responsePDU.GetBytes().ToArray();
            if (bytes.Count() != 5)
            {
                throw new ArgumentException("Invalid byte count for WriteSingleRegister response PDU");
            }

            UInt16 address = UInt16Extensions.FromBytes(bytes[1], bytes[2]);
            Int16 value = Int16Extensions.FromBytes(bytes[3], bytes[4]);
            return new WriteSingleRegisterValidResponse(address, value);
        }

        public class WriteSingleRegisterValidResponse : PDU
        {
            public UInt16 Address { get; private set; }
            public Int16 Value { get; private set; }

            internal WriteSingleRegisterValidResponse(UInt16 address, Int16 value)
                : base(ModbusFunctionCode.PresetSingleRegister)
            {
                Address = address;
                Value = value;
                Data = new byte[]
                {
                    address.HighByte(),
                    address.LowByte(),
                    value.HighByte(),
                    value.LowByte()
                };
            }
        }

        public static WriteSingleRegisterExceptionResponse ExceptionResponse(ExceptionCode exceptionCode)
        {
            return new WriteSingleRegisterExceptionResponse(exceptionCode);
        }

        public class WriteSingleRegisterExceptionResponse : PDU
        {
            public ExceptionCode ExceptionCode { get; private set; }

            internal WriteSingleRegisterExceptionResponse(ExceptionCode exceptionCode)
                : base(ModbusFunctionCode.PresetSingleRegister | ModbusFunctionCode.ErrorMask)
            {
                ExceptionCode = exceptionCode;
                Data = new byte[] { (byte)exceptionCode };
            }
        }
    }
}
