using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace Aula_w_Elektryku.ViewModels
{
    public class CalendarView
    {
        public int Day { get; set; }
        public bool Vis { get; set; } = true;
        public int Year { get; set; }
        public int Month { get; set; }
        public double CountLessions { get; set; }
    }
}
