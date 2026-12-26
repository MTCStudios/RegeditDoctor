using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace RegeditDoctor
{
    public partial class Form1 : Form
    {
        private bool askAgain = false;
        public string wdrive = Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System));

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int RegOpenKeyEx(
            IntPtr hKey,
            string subKey,
            int ulOptions,
            int samDesired,
            out IntPtr phkResult);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int RegDeleteValue(
            IntPtr hKey,
            string lpValueName);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern int RegCloseKey(IntPtr hKey);

        private static readonly IntPtr HKEY_CURRENT_USER = new IntPtr(unchecked((int)0x80000001));
        private static readonly IntPtr HKEY_LOCAL_MACHINE = new IntPtr(unchecked((int)0x80000002));

        private const int KEY_SET_VALUE = 0x0002;

        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(wdrive + @"Windows\regedit.exe");
            }
            catch (Exception)
            {
                if (askAgain == false)
                {
                    if (MessageBox.Show("Regedit can not be opened, maybe it is disabled.\nTry enabling it?", "Regedit Doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                    {
                        button1_Click(null, null);
                    }
                }
                else
                {
                    MessageBox.Show("Regedit can not be opened, maybe it is disabled.\nTry clicking Fix regedit.", "Regedit Doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                    askAgain = false;
                }             
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string subKey = @"Software\Microsoft\Windows\CurrentVersion\Policies\System";
                string valueName = "DisableRegistryTools";
                RegOpenKeyEx(HKEY_CURRENT_USER, subKey, 0, KEY_SET_VALUE, out IntPtr hKey);
                RegDeleteValue(hKey, valueName);
                RegCloseKey(hKey);
                RegOpenKeyEx(HKEY_LOCAL_MACHINE, subKey, 0, KEY_SET_VALUE, out IntPtr hKeyLocalMachine);
                RegDeleteValue(hKeyLocalMachine, valueName);
                RegCloseKey(hKeyLocalMachine);
                if (MessageBox.Show("Regedit has been successfully enabled!\nDo you want to launch it now?", "Regedit Doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    button2_Click(null, null);
                    askAgain = true;
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Regedit could not be enabled", "Regedit Doctor", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
