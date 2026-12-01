using System;
using System.Collections.Generic;
using System.Text;

namespace Modbus.Core
{
    public static class WriteMultipleCoilsPDU
    {
        public static WriteMultipleCoilsRequest Request(UInt16 startingAddress, IEnumerable<bool> values)
        {
            //This should never happen because we are suing UInt16. Should this be removed?
            if (startingAddress < 0 || startingAddress > 65535)
            {
                throw new ArgumentOutOfRangeException(nameof(startingAddress), "Starting address must be between 0 and 65535.");
            }

            if (values.Count() <= 0 || startingAddress + values.Count() > 65535)
            {
                throw new ArgumentException("Request would exceed maximum coil address.");
            }

            return new WriteMultipleCoilsRequest(startingAddress, values);
        }

        public static WriteMultipleCoilsRequest Request(PDU request)
        {
            if (request.FunctionCode != ModbusFunctionCode.ForceMultipleCoils)
            {
                throw new ArgumentException("Invalid function code for WriteMultipleCoils function.");
            }

            var bytes = request.GetBytes();
            UInt16 startingAddress = UInt16Extensions.FromBytes(bytes[1], bytes[2]);
            UInt16 quantity = UInt16Extensions.FromBytes(bytes[3], bytes[4]);
            var byteCount = bytes[5];

            var values = new List<bool>();
            foreach (var b in bytes.Skip(6))
            {
                for (int i = 0; i < 8; i++)
                {
                    values.Add((b & (byte)(1 << i)) != 0);
                }
            }

            return new WriteMultipleCoilsRequest(startingAddress, values);
        }

        public class WriteMultipleCoilsRequest
            : PDU
        {
            public UInt16 StartingAddress { get; private set; }
            public IEnumerable<bool> Values { get; private set; }
            internal WriteMultipleCoilsRequest(UInt16 startingAddress, IEnumerable<bool> values)
                : base(ModbusFunctionCode.ForceMultipleCoils)
            {
                StartingAddress = startingAddress;
                Values = values;

                var bytes = new List<byte>();
                byte workingByte = new byte();
                for (int i = 0; i < values.Count(); i++)
                {
                    if ((i % 8 == 0) && (i > 0))
                    {
                        bytes.Add(workingByte);
                        workingByte = 0;
                    }

                    if (values.ElementAt(i))
                    {
                        workingByte |= (byte)(1 << (i % 8));
                    }
                }
                bytes.Add(workingByte);
                

                Data = new byte[]
                {
                    startingAddress.HighByte(),
                    startingAddress.LowByte(),
                    ((UInt16)values.Count()).HighByte(),
                    ((UInt16)values.Count()).LowByte(),
                    Convert.ToUInt16(Math.Ceiling(values.Count() / 8.0)).LowByte()
                }.Concat(bytes).ToArray();
            }
        }

        public static WriteMultipleCoilsValidResponse ValidResponse(UInt16 startingAddress, UInt16 quantity)
        {
            if (quantity > 2000)
            {
                throw new ArgumentException(nameof(quantity), "WriteMultipelCoils can target a maximum of 2000 coils.");
            }
            return new WriteMultipleCoilsValidResponse(startingAddress, quantity);
        }
        public class WriteMultipleCoilsValidResponse
            : PDU
        {
            public UInt16 StartingAddress { get; private set; }
            public UInt16 Quantity { get; private set; }
            internal WriteMultipleCoilsValidResponse(UInt16 startingAddress, UInt16 quantity)
                : base(ModbusFunctionCode.ForceMultipleCoils)
            {
                StartingAddress = startingAddress;
                Quantity = quantity;

                Data = new byte[]
                {
                    startingAddress.HighByte(),
                    startingAddress.LowByte(),
                    quantity.HighByte(),
                    quantity.LowByte()
                };
            }

        }

        public static WriteMultipleCoilsExceptionResponse ExceptionResponse(ExceptionCode exceptionCode)
        {
            return new WriteMultipleCoilsExceptionResponse(exceptionCode);
        }

        public class WriteMultipleCoilsExceptionResponse
            : PDU
        {
            public ExceptionCode ExceptionCode { get; private set; }

            internal WriteMultipleCoilsExceptionResponse(ExceptionCode exceptionCode)
                : base(ModbusFunctionCode.ForceMultipleCoils | ModbusFunctionCode.ErrorMask)
            {
                ExceptionCode = exceptionCode;

                Data = [(byte)ExceptionCode];
            }
        }
    }
}
