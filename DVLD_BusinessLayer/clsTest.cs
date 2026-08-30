using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsTest
    {
        public enum enMode { AddNew=0, Updated=1};
        private enMode _Mode = enMode.AddNew;
        public int TestID { get; set; }
        public int TestAppointmentID { get; set; }
        public clsTestAppointment TestAppointmentInfo { get; private set; }
        public bool TestResult { get; set; }
        public string Notes { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUsers CreatedByUser;
        public clsTest() 
        {
            this.TestID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = string.Empty;
            this.CreatedByUserID = -1;
            this._Mode = enMode.AddNew;

        }
        private clsTest(int  TestID, int TestAppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            this.TestID = TestID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestAppointmentInfo = clsTestAppointment.FindTestAppointmentByID(TestAppointmentID);
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUser = clsUsers.FindUserByID(CreatedByUserID);
            this._Mode = enMode.Updated;

        }
        public static clsTest FindTestInfoByID(int TestID)
        {
            int TestAppointmentID = -1;
            bool TestResult=false;
            string Notes="";
            int CreatedByUserID = -1;

            if(clsTestData.FindTestByID(TestID, ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID))
            {
                return new clsTest(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            }
            else
                return null;
        }
        public static int NumberOfPassedTests(int LDLAppID)
        {
            return clsTestData.NumberOfPassedTestsByID(LDLAppID);
        }

        private bool _AddNewTest()
        {
            this.TestID = clsTestData.AddNewTest(this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
            return (this.TestID != -1);
        }

        private bool _UpdateTest()
        {
            return clsTestData.UpdateTest(this.TestID, this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
        }

        public bool Save()
        {


            switch(_Mode)
            {
                case enMode.AddNew:
                    if(_AddNewTest())
                    {
                        this._Mode = enMode.Updated;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Updated:
                    return _UpdateTest();
            }
            return false;
        }

        public static bool DeleteTest(int TestID)
        {
            return clsTestData.DeleteTest(TestID);
        }

        public static clsTest GetLastTestPerTestType(int LocalDrivingLicenseApplicationID, clsTestType.enTestType TestTypeID)
        {

            int TestAppointmentID = -1, TestID=-1,CreatedByUserID = -1;
            bool TestResult = false;
            string Notes = "";

            if(clsTestData.GetLastTestPerTestType(LocalDrivingLicenseApplicationID, (int)TestTypeID, ref TestID,ref TestAppointmentID, ref TestResult, ref Notes, ref CreatedByUserID))
            {
                return new clsTest(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
            }
            else
                return null;

        }

        public static clsTest FindLastTestPerPersonAndLicenseClass(int PersonID, int LicenseClassID, clsTestType.enTestType TestTypeID)
        {
            int TestID = -1, TestAppointmentID=-1, CreatedByUserID=-1;
            bool Result=false;
            string Notes = string.Empty;

            if(clsTestData.GetLastTestByPersonAndTestTypeAndLicenseClass(PersonID, (int)TestTypeID, LicenseClassID,ref TestID,ref TestAppointmentID,ref Result,ref Notes,ref CreatedByUserID))
            {
                return new clsTest(TestID, TestAppointmentID, Result, Notes, CreatedByUserID);
            }
            else
                return null;

        }

        public static bool PassedAllTests(int LocalDrivingLicenseApplicationID)
        {
            return clsTestData.NumberOfPassedTestsByID(LocalDrivingLicenseApplicationID) == 3;
        }

    }
}
