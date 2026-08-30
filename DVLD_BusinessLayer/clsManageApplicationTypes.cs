using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsManageApplicationTypes
    {
        public enum enMode { AddNew=0, Update=1}
        enMode _Mode = enMode.AddNew;
        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public float ApplicationFees { get; set; }
        public clsManageApplicationTypes()
        {
            this.ApplicationTypeID = -1;
            this.ApplicationTypeTitle = "";
            this.ApplicationFees = -1;
            _Mode = enMode.AddNew;
        }
        private clsManageApplicationTypes(int  applicationTypeID, string applicationTypeTitle, float applicationFees)
        {
            this.ApplicationTypeID = applicationTypeID;
            this.ApplicationTypeTitle = applicationTypeTitle;
            this.ApplicationFees = applicationFees;
            _Mode = enMode.Update;
        }
        public static DataTable ListAllApplictionTypes()
        {
            return clsManageApplicationTypesData.GetAllApplicationTypesList();
        }
        private bool _UpdateApplicationTypeInfo()
        {
            return clsManageApplicationTypesData.UpdateApplicationTypeInfo(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees);
        }
        private bool _AddNewApplicationType()
        {
            this.ApplicationTypeID = clsManageApplicationTypesData.AddNewApplicationType(this.ApplicationTypeTitle, this.ApplicationFees);
            return (this.ApplicationTypeID != -1);
        }
        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplicationType())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    if(_UpdateApplicationTypeInfo())
                        return true;
                    else
                        return false;
            }


            
            return false;
        }
        public static clsManageApplicationTypes FindApplicationType(int  applicationTypeID)
        {
            string applicationTypeTitle = "";
            float applicationFees = -1;

            if(clsManageApplicationTypesData.FindApplicationTypeInfo(applicationTypeID, ref applicationTypeTitle, ref applicationFees))
            {
                return new clsManageApplicationTypes(applicationTypeID, applicationTypeTitle, applicationFees);
            }
            else
            {
                return null;
            }

        }

        public static clsManageApplicationTypes FindApplicationTypeByTitle(string applicationTitle)
        {
            int ApplicatoinID = -1;
            float applicationFees = -1;

            if (clsManageApplicationTypesData.FindApplicationTypeInfo(applicationTitle, ref ApplicatoinID, ref applicationFees))
            {
                return new clsManageApplicationTypes(ApplicatoinID, applicationTitle, applicationFees);
            }
            else
                return null;
        }

    }
}
