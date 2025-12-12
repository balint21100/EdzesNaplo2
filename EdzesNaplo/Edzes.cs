using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EdzesNaplo
{
    public partial class Edzes : ObservableObject
    {
        [ObservableProperty]
        [property: PrimaryKey]
        [property: AutoIncrement]
        int id;

        [ObservableProperty]
        string title;

        [ObservableProperty]
        DateTime date = DateTime.Today;

        [ObservableProperty]
        string details;

        [ObservableProperty]
        string comment;

        [ObservableProperty]
        double latitude; 

        [ObservableProperty]
        double longitude; 

        public Edzes GetCopy()
        {
            return (Edzes)this.MemberwiseClone();
        }

        public override string ToString()
        {
            return $"Edzésnapló bejegyzés:\n" +
                               $"Cím: {Title}\n" +
                               $"Dátum: {Date.ToShortDateString()}\n" +
                               $"Részletek: {Details}\n" +
                               $"Megjegyzés: {Comment}"; ;
        }
    }
}
