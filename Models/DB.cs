using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Networking;
using Microsoft.Maui.Storage;

namespace Aula_w_Elektryku.Models
{
    public class DB
    {
        Preferences prefs = new Preferences();
        public string errorTitle { get; set; }
        public string errorDialog { get; set; }
        public string errorOkButton { get; set; }
        public void DatabaseOperation(string query)
        {
            try
            {
                if (NetworkAccess.Internet != Connectivity.NetworkAccess)
                    throw new SystemException();
                MySqlConnection connection;
                string constr = $"Server= {prefs.DatabaseIP} ; Database=aulareservations; Uid={prefs.Login}; Pwd= {prefs.Password}; Port=3306;";
                connection = new MySqlConnection(constr);
                connection.Open();
                var cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                errorTitle = "Straciłem kontakt z bazą! (◡︵◡)";
                errorDialog = $"Nie jestem funkcjonalną aplikcją bez Internetu, Houston. Przywróć połączenie ze światem, aby działać dalej :)\nKod błędu: {ex.ToString()}";
                errorOkButton = "Rozumiem, już działam";
            }
        }
        public int DatabaseOperationInt(string query)
        {
            try
            {
                if (NetworkAccess.Internet != Connectivity.NetworkAccess)
                    throw new SystemException();
                MySqlConnection connection;

                string constr = $"Server= {prefs.DatabaseIP} ; Database=aulareservations; Uid={prefs.Login}; Pwd= {prefs.Password}; Port=3306;";
                connection = new MySqlConnection(constr);
                connection.Open();
                var cmd = new MySqlCommand(query, connection);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                connection.Close();
                return count;
            }
            catch
            {
                errorTitle = "Straciłem kontakt z bazą! (◡︵◡)";
                errorDialog = "Nie jestem funkcjonalną aplikcją bez Internetu, Houston. Przywróć połączenie ze światem, aby działać dalej :)";
                errorOkButton = "Rozumiem, już działam"; 
                return 0;
            }
        }
        public List<string> DatabaseOperationList(string query)
        {
            List<string> list = new List<string>();
            try
            {
                if (NetworkAccess.Internet != Connectivity.NetworkAccess)
                    throw new SystemException();
                MySqlConnection connection;
                string constr = $"Server= {prefs.DatabaseIP} ; Database=aulareservations; Uid={prefs.Login}; Pwd= {prefs.Password}; Port=3306;";
                connection = new MySqlConnection(constr);
                connection.Open();
                var cmd = new MySqlCommand(query, connection);
                MySqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(rd.GetString(1));
                }
                connection.Close();
                return list;
            }
            catch (Exception ex)
            {
                errorTitle = "Straciłem kontakt z bazą! (◡︵◡)";
                errorDialog = $"Nie jestem funkcjonalną aplikcją bez Internetu, Houston. Przywróć połączenie ze światem, aby działać dalej :)\nKod błędu: {ex.ToString()}";
                errorOkButton = "Rozumiem, już działam";
                return null;
            }
        }
        public string[,] DatabaseOperation2DTable(string query)
        {
            string[,] table = new string[25,15]; 
            try
            {
                if (NetworkAccess.Internet != Connectivity.NetworkAccess)
                    throw new SystemException();
                MySqlConnection connection;
                string constr = $"Server= {prefs.DatabaseIP} ; Database=aulareservations; Uid={prefs.Login}; Pwd= {prefs.Password}; Port=3306;";
                connection = new MySqlConnection(constr);
                connection.Open();
                var cmd = new MySqlCommand(query, connection);
                MySqlDataReader rd = cmd.ExecuteReader();
                int i = 0 ;
                while (rd.Read())
                {
                    table[i, 0] = rd.GetString(0);
                    table[i, 1] = rd.GetString(1);
                    table[i, 2] = rd.GetString(2);
                    table[i, 3] = rd.GetString(3);
                    table[i, 4] = rd.GetString(4);
                    table[i, 5] = rd.GetString(5);
                    table[i, 6] = rd.GetString(6);
                    table[i, 7] = rd.GetString(7);
                    table[i, 8] = rd.GetString(8);
                    table[i, 9] = rd.GetString(9);
                    i++;
                }
                connection.Close();
                return table;
            }
            catch (Exception ex)
            {
                errorTitle = "Straciłem kontakt z bazą! (◡︵◡)";
                errorDialog = $"Nie jestem funkcjonalną aplikcją bez Internetu, Houston. Przywróć połączenie ze światem, aby działać dalej :)\nKod błędu: {ex.ToString()}";
                errorOkButton = "Rozumiem, już działam";
                return null;
            }
        }
    }
}
