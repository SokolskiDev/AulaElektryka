using System;
using System.Collections.Generic;
using System.Text;

namespace Aula_w_Elektryku
{
    public class Preferences
    {
        public string DatabaseIP { get; } = "[adres ip bazy danych]";
        public string DatabaseIPAlter { get; } = "[alternatywny adres ip bazy danych]";
        public string Password { get; } = "[hasło użytkownika]";
        public string Login { get; } = "[login użytkownika]";
        public string DatabaseName { get; set; } = "aulareservations";
    }
}
