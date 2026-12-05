using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalonSystem.Models
{
    // Этот класс хранит данные о том, кто сейчас сидит за компьютером
    public static class Session
    {
        public static Client CurrentClient { get; set; } = null; // Если null - значит Гость

        public static Master CurrentMaster { get; set; } = null;
    }
}
