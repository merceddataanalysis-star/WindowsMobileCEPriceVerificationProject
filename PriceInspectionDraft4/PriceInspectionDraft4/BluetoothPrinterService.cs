using System;
using System.Data;
using System.IO.Ports;
using System.Text;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PriceInspectionDraft4
{
    /// <summary>
    /// Encapsulates SerialPort + Monarch/Paxar printing commands.
    /// Form calls Open()/Close()/PrintItems().
    /// </summary>
    public sealed class BluetoothPrinterService : IDisposable
    {
        // =========================
        // Constants / configuration
        // =========================
        private readonly string _portName;
        private readonly int _baudRate;

        private const string Divider = "--------------------------------";

        // Printer control bytes
        private const byte ESC = 0x1B;
        private const byte CR = 0x0D;
        private const byte LF = 0x0A;

        // Print mode control (helps widen barcode)
        private const byte SO_36_COL = 0x0E; // wider
        private const byte SI_57_COL = 0x0F; // normal

        // Monarch/Paxar barcode format:
        // ESC Z 4 <len> <height> <digits> CR LF
        private const byte BarcodeHumanReadable = (byte)'Z';
        private const byte BarcodeType_UPC_EAN_JAN = (byte)'4';

        private const byte UpcA_Length = 0x0C; // 12 digits
        private const byte UpcE_Length = 0x07; // 7 digits (UPC-E payload to printer)
        private const byte DefaultBarcodeHeight = 0xA8;


        private enum UpcType { UpcA, UpcE }

        private SerialPort _port;

        public BluetoothPrinterService(string portName, int baudRate)
        {
            _portName = portName;
            _baudRate = baudRate;
        }

        public bool IsOpen
        {
            get { return _port != null && _port.IsOpen; }
        }

        public void Dispose()
        {
            Close();
        }

        public void Close()
        {
            if (_port == null) return;

            try
            {
                if (_port.IsOpen)
                    _port.Close();
            }
            catch { }
            finally
            {
                try { _port.Dispose(); }
                catch { }
                _port = null;
            }
        }

        /// <summary>
        /// Tries to open printer port using BOTH CE naming conventions:
        /// COM6 and COM6:
        /// </summary>
        public bool Open()
        {
            if (_port != null && _port.IsOpen)
                return true;

            Close();

            string[] candidates = new string[] { _portName, _portName + ":" };
            Exception lastEx = null;

            for (int i = 0; i < candidates.Length; i++)
            {
                try
                {
                    SerialPort p = new SerialPort(candidates[i], _baudRate, Parity.None, 8, StopBits.One);
                    p.Handshake = Handshake.None;
                    p.Encoding = Encoding.ASCII;
                    p.WriteTimeout = 2000;
                    p.Open();

                    _port = p;
                    return true;
                }
                catch (Exception ex)
                {
                    lastEx = ex;
                }
            }

            if (lastEx != null)
                MessageBox.Show("Printer init failed: " + lastEx.Message);

            return false;
        }

        /// <summary>
        /// Prints the same format your Form1 currently prints.
        /// Throws on validation/print errors.
        /// </summary>
        public void PrintItems(DataTable table)
        {
            if (table == null) throw new ArgumentNullException("table");
            if (!Open()) throw new InvalidOperationException("Printer not ready.");

            _port.Write("PRICE INSPECTION\r\n");
            _port.Write(DateTime.Now.ToString("MM/dd/yyyy HH:mm") + "\r\n");
            _port.Write(Divider + "\r\n");

            int itemNo = 0;

            foreach (DataRow row in table.Rows)
            {
                string price = (row["Price Advertised"] == null) ? "" : Convert.ToString(row["Price Advertised"]).Trim();
                string desc = (row["Item Description"] == null) ? "" : Convert.ToString(row["Item Description"]).Trim();
                string upc = (row["UPC Code"] == null) ? "" : Convert.ToString(row["UPC Code"]).Trim();

                if (price.Length == 0 && desc.Length == 0 && upc.Length == 0)
                    continue;

                itemNo++;

                _port.Write("Item " + itemNo + "\r\n");
                _port.Write("Price: " + price + "\r\n");
                _port.Write("Desc : " + desc + "\r\n");

                if (upc.Length > 0)
                {
                    //_port.Write("UPC  : " + upc + "\r\n");

                    string digits = KeepDigits(upc);

                    UpcType typeToPrint;
                    string dataForPrinter;

                    if (digits.Length == 12)
                    {
                        typeToPrint = UpcType.UpcA;
                        dataForPrinter = digits;
                    }
                    else if (digits.Length == 8)
                    {
                        // drop number system for printer payload (7 digits)
                        typeToPrint = UpcType.UpcE;
                        dataForPrinter = digits.Substring(1, 7);
                    }
                    else if (digits.Length == 7)
                    {
                        typeToPrint = UpcType.UpcE;
                        dataForPrinter = digits;
                    }
                    else
                    {
                        throw new ArgumentException("UPC must be 12 digits (UPC-A) or 7/8 digits (UPC-E).");
                    }

                    _port.Write("BAR  : " + dataForPrinter + " (" + (typeToPrint == UpcType.UpcE ? "UPC-E" : "UPC-A") + ")\r\n");

                    // widen around barcode
                    _port.Write(new byte[] { SO_36_COL }, 0, 1);

                    byte lenByte = (typeToPrint == UpcType.UpcE) ? UpcE_Length : UpcA_Length;

                    List<byte> cmd = new List<byte>(5 + dataForPrinter.Length + 2);
                    cmd.Add(ESC);
                    cmd.Add(BarcodeHumanReadable);
                    cmd.Add(BarcodeType_UPC_EAN_JAN);
                    cmd.Add(lenByte);
                    cmd.Add(DefaultBarcodeHeight);
                    cmd.AddRange(Encoding.ASCII.GetBytes(dataForPrinter));
                    cmd.Add(CR);
                    cmd.Add(LF);

                    _port.Write(cmd.ToArray(), 0, cmd.Count);

                    _port.Write(new byte[] { SI_57_COL }, 0, 1);
                    _port.Write("\r\n");
                }

                _port.Write(Divider + "\r\n");
            }

            _port.Write("\r\n\r\n\r\n");
        }

        private static string KeepDigits(string s)
        {
            if (s == null) return "";
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch >= '0' && ch <= '9') sb.Append(ch);
            }
            return sb.ToString();
        }
    }
}
