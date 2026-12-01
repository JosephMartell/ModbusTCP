using System;
using Xunit;
using ModbusTCP;
using System.Net;
using System.Collections.Generic;
using System.Linq;
using Xunit.v3;
using FluentAssertions;
using ModbusTCP.Protocol;
using ModbusTCP.Server;
using ModbusTCP.Client;
using Modbus.Core;

namespace ModubusTCPTest
{

    public class ClientTestsFixture
        : IDisposable
    {
        public MBTCPServer MBServer { get; }
        public IMemoryModel MemoryModel = new DictMemoryModel();

        public ClientTestsFixture()
        {
            MBServer = new MBTCPServer(IPAddress.Parse("127.0.0.1"), 502, MemoryModel);
        }

        public void Dispose()
        {
            MBServer.Stop();
        }
    }

    public class ClientTests
        : IClassFixture<ClientTestsFixture>
    {
        private readonly IPAddress testIp = IPAddress.Parse("127.0.0.1");
        ClientTestsFixture serverFixture;

        public ClientTests(ClientTestsFixture fixture)
        {
            serverFixture = fixture;
        }

        [Fact]
        public void Connect_and_disconnect()
        {
            MBTCPClient client = new MBTCPClient(testIp);
            client.Status.Should().Be(ClientStatus.Connected);

            client.Disconnect();
            client.Status.Should().Be(ClientStatus.Disconnected);
        }

        [Fact(DisplayName = "Code 0x01: Read coils")]
        public void Read_coils()
        {
            MBTCPClient client = new MBTCPClient(testIp);

            var testValues = new List<bool>()
            {
                false,
                true,
                false,
                true,
                true,
                false,
                true,
                true,
                true,
                false,
                true,
                true,
                true,
                true
            };

            serverFixture.MemoryModel.Write0x(72, testValues);
            //var responsePDU = serverFixture.MBServer.ProcessRequest(requestPDU);
            //responsePDU.IsExceptionResponse().Should().NotBe(true);
            //var readCoilsResponse = ReadCoilsPDU.ValidResponse(responsePDU);
            serverFixture.MBServer.RespondWithError = false;
            var readValues = client.ReadCoils(72, (UInt16)testValues.Count());
            client.Disconnect();
            readValues.Should().HaveCount(testValues.Count()).And.ContainInOrder(testValues);
        }

        [Fact(DisplayName = "Code 0x02: Read discrete inputs")]
        public void Read_discrete_inputs()
        {
            MBTCPClient client = new MBTCPClient(testIp);
            UInt16 startAddress = (UInt16)Random.Shared.Next(0, 200);
            var testValues = new List<bool>()
            {
                false,
                true,
                false,
                true,
                true,
                false,
                true,
                true,
                true,
                false,
                true,
                true,
                true,
                true
            };
            serverFixture.MemoryModel.Write1x(startAddress, testValues);
            serverFixture.MBServer.RespondWithError = false;
            var readValues = client.ReadDiscreteInputs(startAddress, (UInt16)testValues.Count());
            client.Disconnect();
            readValues.Should().HaveCount(testValues.Count()).And.ContainInOrder(testValues);
        }

        [Fact(DisplayName ="Code 0x03: Read Single Register")]
        public void Read_register()
        {
            MBTCPClient client = new MBTCPClient(testIp);

            serverFixture.MemoryModel.Write4x(1000, new short[] { (Int16)2564 });
            serverFixture.MBServer.RespondWithError = false;
            var values = serverFixture.MemoryModel.Read4x(1000, 1);

            var regs = client.ReadHoldingRegisters(1000, 1);
            regs.First().Should().Be(2564);
            client.Disconnect();
        }

        [Fact(DisplayName = "Code 0x03: Read multiple registers", DisableParallelization = true)]
        public void Read_multiple_registers()
        {
            var testValues = new short[] { 2564, 9999, 9876 };
            serverFixture.MemoryModel.Write4x(1000, testValues);
            serverFixture.MBServer.RespondWithError = false;
            MBTCPClient client = new MBTCPClient(testIp);
            var regs = client.ReadHoldingRegisters(1000, 3).ToList();
            client.Disconnect();
            regs.Should().HaveCount(3).And.ContainInOrder(testValues);
        }

        [Fact(DisplayName = "Code 0x04: Read Input Registers")]
        public void Read_Input_Registers()
        {
            MBTCPClient client = new MBTCPClient(testIp);
            UInt16 startingRegister = (UInt16)Random.Shared.Next(0, 200);

            var testValues = new List<Int16>()
            {
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
                (Int16)Random.Shared.Next(-20000, 20000),
            };
            serverFixture.MemoryModel.Write3x(startingRegister, testValues);
            serverFixture.MBServer.RespondWithError = false;

            var readValues = client.ReadInputRegisters(startingRegister, (UInt16)testValues.Count);
            client.Disconnect();
            readValues.Should().HaveCount(testValues.Count()).And.ContainInOrder(testValues);
        }

        [Fact(DisplayName = "Code 0x05: Write Single Coil")]
        public void Write_Single_Coil()
        {
            MBTCPClient client = new MBTCPClient(testIp);
            UInt16 coilAddress = (UInt16)Random.Shared.Next(0, 200);

            serverFixture.MemoryModel.Write0x(coilAddress, new bool[] { false });
            serverFixture.MBServer.RespondWithError = false;

            client.WriteSingleCoil(coilAddress, true);
            var coilStatus = serverFixture.MemoryModel.Read0x(coilAddress, 1).First();
            coilStatus.Should().BeTrue();

            client.WriteSingleCoil(coilAddress, false);
            coilStatus = serverFixture.MemoryModel.Read0x(coilAddress, 1).First();
            coilStatus.Should().BeFalse();
            client.Disconnect();
        }

        [Fact(DisplayName = "Code 0x06: Write Single Register")]
        public void Write_Single_Register()
        {
            MBTCPClient client = new MBTCPClient(testIp);
            UInt16 registerAddress = (UInt16)Random.Shared.Next(0, 200);
            serverFixture.MemoryModel.Write4x(registerAddress, new Int16[] { 0 });
            serverFixture.MBServer.RespondWithError = false;
            Int16 testValue = (Int16)Random.Shared.Next(-20000, 20000);
            client.WriteSingleRegister(registerAddress, testValue);
            var regValue = serverFixture.MemoryModel.Read4x(registerAddress, 1).First();
            regValue.Should().Be(testValue);
            client.Disconnect();
        }

        [Fact(DisplayName = "Code 0x0F: Write multiple coils")]
        public void Write_Multiple_Coils()
        {
            var testValues = new List<bool>()
            {
                false,
                true,
                false,
                true,
                true,
                false,
                true,
                true,
                true,
                false,
                true,
                true,
                true,
                true
            };
            UInt16 startingAddress = (UInt16)Random.Shared.Next(0, 500);

            serverFixture.MemoryModel.Write0x(startingAddress, new bool[14]);
            serverFixture.MBServer.RespondWithError = false;

            MBTCPClient client = new MBTCPClient(testIp);
            client.WriteMultipleCoils(startingAddress, testValues);

            var memValues = serverFixture.MemoryModel.Read0x(startingAddress, (UInt16)testValues.Count());

            memValues.Should().HaveCount(testValues.Count()).And.ContainInOrder(testValues);
            client.Disconnect();
            
        }

        [Fact(DisplayName = "Code 0x10: Write Single Register")]
        public void Write_register()
        {
            serverFixture.MBServer.RespondWithError = false;
            MBTCPClient client = new MBTCPClient(testIp);
            Int16 testValue = 9999;
            IEnumerable<Int16> writeData = new List<Int16>() { testValue };
            client.WriteMultipleRegisters(1001, writeData);
            client.Disconnect();
            var values = serverFixture.MemoryModel.Read4x(1001, 1);

            values.First().Should().Be(testValue);
        }

        [Fact(DisplayName = "Code 0x10: Write multiple registers")]
        public void Write_multiple_registers()
        {
            serverFixture.MBServer.RespondWithError = false;
            MBTCPClient client = new MBTCPClient(testIp);
            List<Int16> writeData = new List<Int16>() { 5555, 6666, 7777, 8888 };
            client.WriteMultipleRegisters(1005, writeData);
            client.Disconnect();

            var regs = serverFixture.MemoryModel.Read4x(1005, 4).ToList();
            regs.Should().HaveCount(4).And.ContainInOrder(writeData);
        }

        [Fact(DisplayName = "Bad response from server throws exception.")]
        public void Bad_response_throws_exception()
        {
            serverFixture.MBServer.RespondWithError = true;
            MBTCPClient client = new MBTCPClient(testIp);
            List<Int16> writeData = new List<Int16> { 123, 456, 789, 1234 };
            var action = () => client.WriteMultipleRegisters(500, writeData);
            action.Should().Throw<Exception>("Because the server responded with an error response.");
        }

        [Fact(DisplayName = "Verify memory model")]
        public void Verify_memory_model()
        {
            var testValues = new short[] { 2564, 9999, 9876 };
            serverFixture.MemoryModel.Write4x(1000, testValues);
            var values = serverFixture.MemoryModel.Read4x(1000, 3);
            values.Should().ContainInOrder(testValues);
        }
    }
}
