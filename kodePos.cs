using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tpmodul3_103082400023
{
    internal class kodePos
    {
        public Dictionary<string, string> tabelKelurahan;
        public kodePos()
        {
            tabelKelurahan = new Dictionary<string, string>();
            tabelKelurahan.Add("Batununggal", "40266");
            tabelKelurahan.Add("Kujangsari", "40287");
            tabelKelurahan.Add("Mengger", "40267");
            tabelKelurahan.Add("Wates", "40256");
            tabelKelurahan.Add("Cijaura", "40287");
            tabelKelurahan.Add("Jatisari", "40286");
            tabelKelurahan.Add("Margasari", "40286");
            tabelKelurahan.Add("Sekejati", "40286");
            tabelKelurahan.Add("Kebonwaru", "40272");
            tabelKelurahan.Add("Malerr", "40274");
            tabelKelurahan.Add("Samoja", "40273");
        }

        public string getKodePos(string kelurahan)
        {
            if (tabelKelurahan.ContainsKey(kelurahan))
            {
                return tabelKelurahan[kelurahan];
            }
            else
            {
                return "Kelurahan Tidak ada";
            }
        }
    }
}
