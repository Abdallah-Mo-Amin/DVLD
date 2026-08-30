using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsTestType
    {
        public enum enMode { AddNew=0, Update=1 }
        private enMode _Mode = enMode.AddNew;

        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 }
        public clsTestType.enTestType ID { get; set; }
        //public int TestTypeID { get; set; }
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription { get; set; }
        public float TestTypeFees { get; set; }

        public clsTestType()
        {
            this.ID = enTestType.VisionTest;
            this.TestTypeTitle = string.Empty;
            this.TestTypeDescription = string.Empty;
            this.TestTypeFees = 0;
            this._Mode = enMode.AddNew;
        }

        private clsTestType(clsTestType.enTestType  testTypeID, string testTypeTitle, string testTypeDescription, float testTypeFees)
        {
            this.ID = testTypeID;
            this.TestTypeTitle = testTypeTitle;
            this.TestTypeDescription = testTypeDescription;
            this.TestTypeFees = testTypeFees;
            this._Mode = enMode.Update;
        }

        public static clsTestType FindTestType(clsTestType.enTestType TestTypeID)
        {
            string testTypeTitle="", testTypeDescription = "";
            float testTypeFees = 0;

            if (clsTestTypeData.FindTestTypeInfo(Convert.ToInt32(TestTypeID),ref testTypeTitle, ref testTypeDescription, ref testTypeFees))
            {
                return new clsTestType(TestTypeID, testTypeTitle, testTypeDescription, testTypeFees);
            }
            else
            {
                return null;
            }
        }

        private bool _UpdateTestType()
        {
            return clsTestTypeData.UpdateTestTypeInfo(Convert.ToInt32(this.ID), this.TestTypeTitle, this.TestTypeDescription, this.TestTypeFees);
        }

        private bool _AddNewTestType()
        {
            this.ID = (clsTestType.enTestType)clsTestTypeData.AddNewTestType(this.TestTypeTitle, this.TestTypeDescription, this.TestTypeFees);
            return (this.TestTypeTitle != "");
        }

        public  bool Save()
        {

            switch(_Mode)
            {
                case enMode.AddNew:
                    if(_AddNewTestType())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateTestType();

            }

            return false;
        }

        public static DataTable ListAllTestTypes()
        {
            return clsTestTypeData.ListTestTypes();
        }

    }
}
