using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsCountries
    {
        public int ID {  get; set; }
        public string CountryName { get; set; }


        public clsCountries()
        {
            this.ID = -1;
            this.CountryName = "";
        }
        private clsCountries(int id, string countryName)
        {
            this.ID = id;
            this.CountryName = countryName;
        }
        public static clsCountries Find(int CountryID)
        {
            string CountryName = "";
            if (clsCountriesData.FindCountryByID(CountryID, ref CountryName))
                return new clsCountries(CountryID, CountryName);
            else
                return null;
        }
        public static clsCountries Find(string CountryName)
        {
            int ID = -1;
            if(clsCountriesData.FindCountryByName(ref ID, CountryName))
                return new clsCountries(ID, CountryName);
            else
                return null;
        }
        public static DataTable ListAllCountries()
        {
            return clsCountriesData.GetAllCounties();
        }

    }
}
