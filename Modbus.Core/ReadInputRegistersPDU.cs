using System;
using System.Collections.Generic;
using System.Text;

namespace Modbus.Core
{
    public static class ReadInputRegistersPDU
    {
        public static ReadInputRegistersRequest Request(UInt16 startingAddress, UInt16 quantity)
        {
            if (quantity < 1 || quantity > 125)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be between 1 and 125.");
            }

            if (startingAddress + quantity > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(startingAddress), "Starting address and quantity exceed the maximum addressable range.");
            }

            return new ReadInputRegistersRequest(startingAddress, quantity);
        }

        public static ReadInputRegistersRequest Request(PDU requestPDU)
        {
            if (requestPDU.FunctionCode != ModbusFunctionCode.ReadInputRegisters)
            {
                throw new ArgumentException("Invalid request type for ReadInputRegisters");
            }
            var bytes = requestPDU.GetBytes().ToArray();
            if (bytes.Count() != 5)
            {
                throw new ArgumentException("Invalid byte count for ReadInputRegisters request PDU");
            }
            UInt16 startingAddress = UInt16Extensions.FromBytes(bytes[1], bytes[2]);
            UInt16 quantity = UInt16Extensions.FromBytes(bytes[3], bytes[4]);

            return Request(startingAddress, quantity);
        }

        public class ReadInputRegistersRequest
            : PDU
        {
            public UInt16 StartingAddress { get; private set; }
            public UInt16 Quantity { get; private set; }

            internal ReadInputRegistersRequest(UInt16 startingAddress, UInt16 quantity)
                :base(ModbusFunctionCode.ReadInputRegisters)
            {
                StartingAddress = startingAddress;
                Quantity = quantity;

                Data = new byte[]
                {
                    StartingAddress.HighByte(),
                    StartingAddress.LowByte(),
                    Quantity.HighByte(),
                    Quantity.LowByte()
                };
            }
        }

        public static ReadInputRegistersValidResponse ValidResponse(IEnumerable<Int16> data)
        {
            return new ReadInputRegistersValidResponse(data);
        }

        public static ReadInputRegistersValidResponse ValidResponse(PDU pdu)
        {
            if (pdu.FunctionCode != ModbusFunctionCode.ReadInputRegisters)
            {
                throw new ArgumentException("Invalid response type for ReadInputRegisters");
            }
            var bytes = pdu.GetBytes().ToArray();
            if (bytes.Count() < 3)
            {
                throw new ArgumentException("Invalid byte count for ReadInputRegisters response PDU");
            }
            int byteCount = bytes[1];
            if (bytes.Count() != byteCount + 2)
            {
                throw new ArgumentException("Byte count does not match the actual data length in ReadInputRegisters response PDU");
            }
            List<Int16> values = new List<Int16>();
            for (int i = 2; i < bytes.Count(); i += 2)
            {
                Int16 value = Int16Extensions.FromBytes(bytes[i], bytes[i + 1]);
                values.Add(value);
            }
            return ValidResponse(values);
        }

        public class ReadInputRegistersValidResponse
            : PDU
        {
            public IEnumerable<Int16> Values { get; private set; }
            internal ReadInputRegistersValidResponse(IEnumerable<Int16> values)
                : base(ModbusFunctionCode.ReadInputRegisters)
            {
                Values = values;
                List<byte> bytes = new List<byte>();
                bytes.Add((byte)(values.Count() * 2));
                foreach (var value in values)
                {
                    bytes.Add(value.HighByte());
                    bytes.Add(value.LowByte());
                }
                Data = bytes.ToArray();
            }
        }

        public static ReadInputRegistersExceptionResponse ExceptionResponse(ExceptionCode exceptionCode)
        {
            return new ReadInputRegistersExceptionResponse(exceptionCode);
        }

        public class ReadInputRegistersExceptionResponse
            : PDU
        {
            public ExceptionCode ExceptionCode { get; private set; }
            internal ReadInputRegistersExceptionResponse(ExceptionCode exceptionCode)
                : base(ModbusFunctionCode.ReadInputRegisters | ModbusFunctionCode.ErrorMask)
            {
                ExceptionCode = exceptionCode;
            }
        }
    }
}
