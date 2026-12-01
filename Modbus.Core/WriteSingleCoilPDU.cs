using System;
using System.Collections.Generic;
using System.Text;

namespace Modbus.Core
{
    public static class WriteSingleCoilPDU
    {
        public static WriteSingleCoilRequest Request(UInt16 coil, bool value)
        {
            if (coil < 1 || coil > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(coil), "Coil address must be a valid number between 0 and 65535.");
            }

            return new WriteSingleCoilRequest(coil, value);
        }

        public static WriteSingleCoilRequest Request(PDU requestPDU)
        {
            if (requestPDU.FunctionCode != ModbusFunctionCode.ForceSingleCoil)
            {
                throw new ArgumentException("Invalid function code for WriteSingleCoil");
            }

            var bytes = requestPDU.GetBytes().ToArray();
            if (bytes.Count() != 5)
            {
                throw new ArgumentException("Invalid byte count for WriteSingleCoil request PDU");
            }

            if ((bytes[3] != 0x00) && (bytes[3] != 0xff))
            {
                throw new ArgumentException("Invalid requested state. Must either be 0xff00 or 0x0000");
            }

            UInt16 coil = UInt16Extensions.FromBytes(bytes[1], bytes[2]);
            bool value = (bytes[3] != 0);
            return new WriteSingleCoilRequest(coil, value);
        }

        public class WriteSingleCoilRequest
            : PDU
        {
            public bool Value { get; private set; }
            public ushort Coil { get; }

            internal WriteSingleCoilRequest(UInt16 coil, bool value)
                : base(ModbusFunctionCode.ForceSingleCoil)
            {
                Coil = coil;
                Value = value;

                Data = new byte[]
                {
                    coil.HighByte(),
                    coil.LowByte(),
                    (byte)(value ? 0xff : 0x00),
                    (0x00)
                };
            }

        }

        public static WriteSingleCoilValidResponse ValidResponse(UInt16 coil, bool value)
        {
            if (coil < 1 || coil > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(coil), "Coil address invalid");
            }
            return new WriteSingleCoilValidResponse(coil, value);
        }

        public static WriteSingleCoilValidResponse ValidResponse(PDU requestPDU)
        {
            if (requestPDU.FunctionCode != ModbusFunctionCode.ForceSingleCoil)
            {
                throw new ArgumentException("Invalid function code for WriteSingleCoild PDU");
            }

            var bytes = requestPDU.GetBytes().ToArray();
            if (bytes.Count() != 5)
            {
                throw new ArgumentException("Invalid byte count for WriteSingleCoil response");
            }

            if ((bytes[3] != 0x00) && (bytes[3] != 0xff))
            {
                throw new ArgumentException("Invalid requested state. Must either be 0xff00 or 0x0000");
            }

            UInt16 coil = UInt16Extensions.FromBytes(bytes[1], bytes[2]);
            bool value = (bytes[3] != 0);
            return new WriteSingleCoilValidResponse(coil, value);
        }

        public class WriteSingleCoilValidResponse
            : PDU
        {
            public bool Value { get; private set; }
            public UInt16 Coil { get; private set; }

            internal WriteSingleCoilValidResponse(UInt16 coil, bool value)
                : base(ModbusFunctionCode.ForceSingleCoil)
            {
                Coil = coil;
                Value = value;

                Data = new byte[]
                {
                    coil.HighByte(),
                    coil.LowByte(),
                    (byte)(value ? 0xff : 0x00),
                    (0x00)
                };
            }
        }

        public static WriteSingleCoilExceptionResponse ExceptionResponse(ExceptionCode exceptionCode)
        {
            return new WriteSingleCoilExceptionResponse(exceptionCode);
        }

        public class WriteSingleCoilExceptionResponse
            : PDU
        {
            public ExceptionCode ExceptionCode { get; private set; }
            internal WriteSingleCoilExceptionResponse(ExceptionCode exceptionCode)
                : base(ModbusFunctionCode.ForceSingleCoil | ModbusFunctionCode.ErrorMask)
            {
                ExceptionCode = exceptionCode;
            }
        }
    }
}
