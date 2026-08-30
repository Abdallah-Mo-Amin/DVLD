using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsTestAppointment
    {
        public enum enMode { AddNew=1, Update=2 }
        private enMode _Mode = enMode.AddNew;
        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public clsTestType.enTestType TestType { get; private set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public clsLocalDrivingLicenseApplication LocalDrivingLicenseApplicationInfo { get; private set; }
        public DateTime AppointmentDate { get; set; }
        public float PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int RetakeTestApplicationID { get; set; }
        public clsApplication RetakeTestAppInfo { get; set; }


        public clsTestAppointment()
        {
            this.TestAppointmentID = -1;
            this.TestTypeID = -1;
            this.LocalDrivingLicenseApplicationID = -1;
            this.AppointmentDate= DateTime.MinValue;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.IsLocked = false;
            this.RetakeTestApplicationID = -1;
            this._Mode = enMode.AddNew;
        }

        private clsTestAppointment(int testAppointmentID, int testTypeID, int localDrivingLicenseApplicationID, DateTime appointmentDate, float paidFees, int createdByUserID, bool isLocked, int retakeTestApplicationID)
        {
            this.TestAppointmentID = testAppointmentID;
            this.TestTypeID = testTypeID;
            this.TestType = (clsTestType.enTestType)testTypeID;
            this.LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            this.LocalDrivingLicenseApplicationInfo = clsLocalDrivingLicenseApplication.FindLocalDrivingLicenseApplicationByID(localDrivingLicenseApplicationID);
            this.AppointmentDate = appointmentDate;
            this.PaidFees = paidFees;
            this.CreatedByUserID = createdByUserID;
            this.IsLocked = isLocked;
            this.RetakeTestApplicationID = retakeTestApplicationID;
            this.RetakeTestAppInfo = clsApplication.GetApplicationInfoByID(retakeTestApplicationID);
            this._Mode = enMode.Update;
        }

        public static clsTestAppointment FindTestAppointmentByID(int testAppointmentID)
        {
            int testTypeID = -1, localDrivingLicenseApplicationID = -1, createdByUserID=-1, retakeTestApplicationID=-1;
            DateTime appointmentDate = DateTime.MinValue;
            float paidFees=0;
            bool isLocked= false;

            if(clsTestAppointmentData.FindTestAppointmentByID(testAppointmentID, ref testTypeID, ref localDrivingLicenseApplicationID, ref appointmentDate, ref paidFees, ref createdByUserID, ref isLocked,ref retakeTestApplicationID))
            {
                return new clsTestAppointment(testAppointmentID, testTypeID, localDrivingLicenseApplicationID, appointmentDate, paidFees, createdByUserID, isLocked, retakeTestApplicationID);
            }
            else
                return null;


        }


        private bool _AddNewTestAppointment()
        {
            this.TestAppointmentID = clsTestAppointmentData.AddNewTestAppointment(this.TestTypeID, this.LocalDrivingLicenseApplicationID,
                this.AppointmentDate, this.PaidFees, this.CreatedByUserID, this.IsLocked, this.RetakeTestApplicationID);
            return (this.TestAppointmentID != -1);
        }

        private bool _UpdateTestAppintment()
        {
            return clsTestAppointmentData.UpdateTestAppointment(this.TestAppointmentID, this.TestTypeID, 
                this.LocalDrivingLicenseApplicationID, this.AppointmentDate, this.PaidFees, this.CreatedByUserID, 
                this.IsLocked, this.RetakeTestApplicationID);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    {
                        if(_AddNewTestAppointment())
                        {
                            this._Mode = enMode.Update;
                            return true;
                        }
                        else
                            { 
                            return false; 
                        }
                    }
                case enMode.Update:
                    return _UpdateTestAppintment();
            }

            return false;
        }

        public static bool DeleteTestAppointment(int TestAppintmentID)
        {
            return clsTestAppointmentData.DeleteTestAppointment(TestAppintmentID);
        }

        public static DataTable GetTestAppointmentData(int LDLAppID ,clsTestType.enTestType TestTypeID)
        {
            return clsTestAppointmentData.GetApplicationTestAppointmentPerTestType(LDLAppID, (int)TestTypeID);
        }

        public static int FindTestAppointmentID(int LDLAppID, clsTestType.enTestType TestTypeID)
        {
            return clsTestAppointmentData.FindLastTestAppointmentID(LDLAppID , (int)TestTypeID);
        }

        public static DataTable GetAllTestAppointments()
        {
            return clsTestAppointmentData.GetAllTestAppointments();
        }

        public static clsTestAppointment GetLastTestAppointmentByID(int LDLAppID, int TestTypeID)
        {
            int testAppointmentID = -1, localDrivingLicenseApplicationID = -1, createdByUserID = -1, retakeTestApplicationID = -1;
            DateTime appointmentDate = DateTime.MinValue;
            float paidFees = 0;
            bool isLocked = false;

            if(clsTestAppointmentData.GetLastTestAppointmentByID(LDLAppID, TestTypeID, ref testAppointmentID, ref localDrivingLicenseApplicationID, 
                ref appointmentDate, ref paidFees, ref createdByUserID, ref isLocked, ref retakeTestApplicationID))
            {
                return new clsTestAppointment(testAppointmentID, TestTypeID, localDrivingLicenseApplicationID, appointmentDate, paidFees, createdByUserID, isLocked, retakeTestApplicationID);
            }
            else
                return null;
        }

        public int TestID { get { return _GetTestID(); } }

        private int _GetTestID()
        {
            return clsTestAppointmentData.GetTestID(this.TestAppointmentID);
        }
    
        public static bool LockTestAppointment(int TestAppointmentID)
        {
            return clsTestAppointmentData.LockTestAppointment(TestAppointmentID);
        }

    }
}
