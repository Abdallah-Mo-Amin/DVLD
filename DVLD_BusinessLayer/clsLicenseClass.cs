using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsLicenseClass
    {
        public enum enMode { AddNew=0, Update=1}
        enMode _Mode = enMode.AddNew;
        public int LicenseClassID { get; set; }
        public string ClassName { get; set; }
        public string ClassDescription { get; set; }
        public byte MinimumAllowedAge { get; set; }
        public byte ValidityLength {  get; set; }
        public float ClassFees { get; set; }
        public clsLicenseClass()
        {
            this.LicenseClassID = -1;
            this.ClassName = string.Empty;
            this.ClassDescription = string.Empty;
            this.MinimumAllowedAge = 0;
            this.ValidityLength = 0;
            this.ClassFees = -1;
            _Mode = enMode.AddNew;
        }
        private clsLicenseClass(int  licenseClassID, string className, string classDescription, byte minimumAllowedAge, byte validityLength, float classFees)
        {
            this.LicenseClassID = licenseClassID;
            this.ClassName = className;
            this.ClassDescription = classDescription;
            this.MinimumAllowedAge = minimumAllowedAge;
            this.ValidityLength = validityLength;
            this.ClassFees = classFees;
            _Mode = enMode.Update;
        }
        public static clsLicenseClass FindLicenseClassById(int  licenseClassID)
        {
            string ClassName = "", ClassDescription = "";
            byte MinAllowedAge= 0, ValityLength=0;
            float ClassFees = -1;

            bool isFound = clsLicenseClassData.FindLicenseClassByID(licenseClassID, ref ClassName, ref ClassDescription, ref MinAllowedAge, ref ValityLength, ref ClassFees);

            if(isFound) 
                return new clsLicenseClass(licenseClassID, ClassName, ClassDescription, MinAllowedAge, ValityLength, ClassFees);
            else
                return null;
        }
        public static clsLicenseClass FindLicenseClassByName(string ClassName)
        {
            int LicenseClassID = -1;
            string  ClassDescription = "";
            byte MinAllowedAge = 0, ValityLength = 0;
            float ClassFees = -1;

            bool isFound = clsLicenseClassData.FindLicenseClassByClassName(ClassName, ref LicenseClassID ,ref ClassDescription, ref MinAllowedAge, ref ValityLength, ref ClassFees);

            if (isFound)
                return new clsLicenseClass(LicenseClassID, ClassName, ClassDescription, MinAllowedAge, ValityLength, ClassFees);
            else
                return null;
        }
        public static DataTable ListAllLicenseClasses()
        {
            return clsLicenseClassData.GetAllLicenseClasses();
        }


        private bool _AddNewLicenseClass()
        {
            this.LicenseClassID = clsLicenseClassData.AddNewLicenseClass(this.ClassName, this.ClassDescription, this.MinimumAllowedAge ,this.ValidityLength,this.ClassFees);
            return this.LicenseClassID != -1;
        }
        private bool _UpdateLicenseClass()
        {
            return clsLicenseClassData.UpdateLicenseClass(this.LicenseClassID, this.ClassName, this.ClassDescription, this.MinimumAllowedAge, this.ValidityLength, this.ClassFees);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    if(_AddNewLicenseClass())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdateLicenseClass();
            }

            return false;
        }


    }
}
