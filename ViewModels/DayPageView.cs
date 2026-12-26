using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Aula_w_Elektryku.ViewModels
{
    public class DayPageView
    {
        public int LessionNumber { get; set; }
        public string IsReserved { get; set; } = "Wolne";
        public string ReservationName { get; set; }
        public string LessionTime { get; set; }
        public string EarlierEndLabelTime { get; set; } = "";

    }
}
