namespace Modbus.Core
{
    public static class ReadDiscreteInputsPDU
    {
        public static ReadDiscreteInputsRequest Request(UInt16 startAddress, UInt16 quantity)
        {
            return new ReadDiscreteInputsRequest(startAddress, quantity);
        }

        public static ReadDiscreteInputsRequest Request(PDU pdu)
        {
            if (pdu.FunctionCode != ModbusFunctionCode.ReadDiscreteInputs)
            {
                throw new ArgumentException($"Invalid function code for ReadDiscreteInputs request: {pdu.FunctionCode}");
            }

            var bytes = pdu.GetBytes();
            if (bytes.Length != 5)
            {
                throw new ArgumentException("Invalid PDU length for ReadDiscreteInputs request.");
            }

            UInt16 startAddress = UInt16Extensions.FromBytes(bytes[1], bytes[2]);
            UInt16 quantity = UInt16Extensions.FromBytes(bytes[3], bytes[4]);
            return new ReadDiscreteInputsRequest(startAddress, quantity);
        }

        public class ReadDiscreteInputsRequest 
            : PDU
        {
            public UInt16 StartAddress { get; set; }
            public UInt16 Quantity { get; set; }

            internal ReadDiscreteInputsRequest(UInt16 startAddress, UInt16 quantity)
                : base(ModbusFunctionCode.ReadDiscreteInputs)
            {
                StartAddress = startAddress;
                Quantity = quantity;
                Data = new byte[]
                {
                    startAddress.HighByte(),
                    startAddress.LowByte(),
                    quantity.HighByte(),
                    quantity.LowByte()
                };
            }
        }

        public static ReadDiscreteInputsValidResponse ValidResponse(IEnumerable<bool> inputStatus)
        {
            return new ReadDiscreteInputsValidResponse(inputStatus);
        }

        public static ReadDiscreteInputsValidResponse ValidResponse(PDU pdu)
        {
            if (pdu.FunctionCode != ModbusFunctionCode.ReadDiscreteInputs)
            {
                throw new ArgumentException($"Invalid function code for ReadDiscreteInputs response: {pdu.FunctionCode}");
            }

            var bytes = pdu.GetBytes();
            if (bytes.Length < 3)
            {
                throw new ArgumentException("Invalid PDU length for ReadDiscreteInputs response.");
            }

            byte byteCount = bytes[1];
            if (bytes.Length - 2 != byteCount)
            {
                throw new ArgumentException("Byte count does not match length of PDU");
            }

            var inputStatus = new List<bool>();
            foreach (var b in bytes.Skip(2))
            {
                for (int i = 0; i < 8; i++)
                {
                    inputStatus.Add(((1 << i) & b) > 0);
                }
            }

            return new ReadDiscreteInputsValidResponse(inputStatus);
        }

        public class ReadDiscreteInputsValidResponse 
            : PDU
        {
            public IEnumerable<bool> InputStatus { get; set; }

            internal ReadDiscreteInputsValidResponse(IEnumerable<bool> inputStatus)
                : base(ModbusFunctionCode.ReadDiscreteInputs)
            {
                InputStatus = inputStatus;

                var bytes = new List<byte>();
                byte workingByte = 0;
                for (int i = 0; i < inputStatus.Count(); i++)
                {
                    if (i % 8 == 0 && i != 0)
                    {
                        bytes.Add(workingByte);
                        workingByte = 0;
                    }

                    if (inputStatus.ElementAt(i))
                    {
                        workingByte |= (byte)(1 << (i % 8));
                    }
                }

                bytes.Add(workingByte);
                Data = new byte[] { (byte)bytes.Count }.Concat(bytes).ToArray();
            }
        }

        public static ReadDiscreteInputsExceptionResponse ExceptionResponse(ExceptionCode exceptionCode)
        {
            return new ReadDiscreteInputsExceptionResponse(exceptionCode);
        }

        public class ReadDiscreteInputsExceptionResponse 
            : PDU
        {
            public ExceptionCode ExceptionCode { get; set; }

            internal ReadDiscreteInputsExceptionResponse(ExceptionCode exceptionCode)
                : base(ModbusFunctionCode.ReadDiscreteInputs | ModbusFunctionCode.ErrorMask)
            {
                ExceptionCode = exceptionCode;
                Data = new byte[] { (byte)exceptionCode };
            }
        }
    }
}
