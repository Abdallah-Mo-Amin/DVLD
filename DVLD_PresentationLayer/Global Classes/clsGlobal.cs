using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace DVLD_PresentationLayer.Global_Classes
{
    internal static class clsGlobal
    {

        public static bool RemeberUsernameAndPassword(string Username, string Password)
        {
            try
            {
                string currentDirectory = System.IO.Directory.GetCurrentDirectory();
                string filePath = currentDirectory + "\\data.txt";

                if(Username == "" && File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }

                string dataToSave = Username + "#//#" + Password;
                using(StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine(dataToSave);
                    return true;
                }

            }
            catch(Exception ex) 
            {
                MessageBox.Show($"An Error Accure {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool RemeberUsernameAndPasswordInRegistry(string username, string password)
        {
            string keyPath = @"HKEY_CURRENT_USER\Software\DVLD";

            string vnUserName = "Username";
            string vnPassword = "Password";

            try
            {

                if (username == "")
                {
                    // Open the registry key in read/write mode with explicit registry view
                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                    {
                        using (RegistryKey key = baseKey.OpenSubKey(@"Software\DVLD", true))
                        {
                            if (key != null)
                            {
                                // Delete the specified value
                                key.DeleteValue(vnUserName,false);
                                key.DeleteValue(vnPassword, false);
                                MessageBox.Show($"Successfully deleted value '{vnUserName} and {vnPassword}' from registry key '{keyPath}'");
                            }
                            else
                            {
                                MessageBox.Show($"Registry key '{keyPath}' not found");
                            }
                        }
                    }
                    return true;
                    /* using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\DVLD", true))
                     {
                         if (key != null)
                         {
                             key.DeleteValue(vnUserName, false);
                             key.DeleteValue(vnPassword, false);
                         }
                         return true;
                     }*/
                }
                else
                {
                    Registry.SetValue(keyPath, vnUserName, username, RegistryValueKind.String);
                    Registry.SetValue(keyPath, vnPassword, password, RegistryValueKind.String);
                    return true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An Error Accure {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        public static bool GetStroedCridintional(ref string Username,  ref string Password)
        {
            try
            {
                string currentDirectory = Directory.GetCurrentDirectory();
                string filePath = currentDirectory + "\\data.txt";
                if(File.Exists(filePath))
                {
                    using(StreamReader  reader = new StreamReader(filePath))
                    {
                        string Line = "";
                        while((Line = reader.ReadLine()) != null)
                        {
                            string[] result = Line.Split(new string[] {"#//#"}, StringSplitOptions.None);
                            Username = result[0];
                            Password = result[1];
                        }
                    }
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch(Exception ex)
            {
                MessageBox.Show($"An Error Accure {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool GetStroredCridintionalFromRegistry(ref string Username, ref string Password)
        {
            string keyPath = @"HKEY_CURRENT_USER\Software\DVLD";
            string vnUserName = "Username";
            string vnPassword = "Password";
            try
            {
                Username = Registry.GetValue(keyPath, vnUserName, null) as string;
                Password = Registry.GetValue(keyPath, vnPassword, null) as string;

                if(Username != null &&  Password != null) 
                    return true;
                else
                    return false;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An Error Accure {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

    }
}
