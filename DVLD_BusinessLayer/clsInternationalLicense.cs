using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsInternationalLicense:clsApplication
    {
        public enum enMode { AddNew=0, Update=1 }
        public enMode Mode = enMode.AddNew;

        public int InternationalLicenseID { get; set; }
        public int DriverID { get; set; }
        public clsDriver DriverInfo { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }

        public clsInternationalLicense()
        {
            this.ApplicationTypeID = (int)enApplicationType.NewInternationalLicense;

            this.InternationalLicenseID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.MinValue;
            this.ExpirationDate = DateTime.MinValue;
            this.IsActive = false;

            this.Mode = enMode.AddNew;
        }

        private clsInternationalLicense(int applicationID, int applicantPersonID, DateTime applicationDate,
                                 enApplicationStatus applicationStatus, DateTime lastStatusDate, decimal paidFees, int createdByUserID,
                                  int internationalLicenseID, int driverID, int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate, bool isActive)
        {
            base.ApplicationID = applicationID;
            base.ApplicantPersonID = applicantPersonID;
            base.ApplicationDate = applicationDate;
            base.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            base.ApplicationStatus = applicationStatus;
            base.LastStutusDate = lastStatusDate;
            base.PaidFees = paidFees;
            base.CreatedByUserID = createdByUserID;

            this.InternationalLicenseID = internationalLicenseID;
            this.DriverID = driverID;
            this.DriverInfo = clsDriver.FindDriverInfoByID(driverID);
            this.IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.IsActive = isActive;
            this.CreatedByUserID = createdByUserID;

            this.Mode = enMode.Update;
        }

        private bool _AddNewInternationalLicense()
        {
            this.InternationalLicenseID = clsInternationalLicenseData.AddNewInternationalDrivingLicense(this.ApplicationID, this.DriverID, 
                this.IssuedUsingLocalLicenseID, DateTime.Now, this.ExpirationDate, 
                this.IsActive, this.CreatedByUserID);

            return this.InternationalLicenseID != -1;
        }

        private bool _UpdateInternationalLicense()
        {
            return clsInternationalLicenseData.UpdateInternationalLicense(this.InternationalLicenseID, this.ApplicationID, this.DriverID,
                this.IssuedUsingLocalLicenseID, DateTime.Now, this.ExpirationDate,
                this.IsActive, this.CreatedByUserID);
        }

        public static DataTable GetAllInternationalLicenses()
        {
            return clsInternationalLicenseData.GetAllInternationalLicenses();
        }
        public static clsInternationalLicense Find(int InternationalLicenseID)
        {
            int applicationId=-1, driverId=-1, issuedUsingLocalLicenseID=-1, createdByUserID=-1;
            DateTime issueDate=DateTime.MinValue, expirationDate=DateTime.MinValue;
            bool isActive=false;

            if(clsInternationalLicenseData.GetInternationalLicenseInfoByID(InternationalLicenseID,ref applicationId, ref driverId, ref issuedUsingLocalLicenseID, 
                ref issueDate, ref expirationDate, ref isActive, ref createdByUserID))
            {
                clsApplication Application = clsApplication.GetApplicationInfoByID(applicationId);

                return new clsInternationalLicense(applicationId, Application.ApplicantPersonID, Application.ApplicationDate, Application.ApplicationStatus,
                    Application.LastStutusDate, Application.PaidFees, Application.CreatedByUserID, InternationalLicenseID, driverId, issuedUsingLocalLicenseID,
                    issueDate, expirationDate, isActive);
                
            }
            else
            {
                return null;
            }

        }

        public bool Save()
        {
            base.Mode = (clsApplication.enMode)Mode;
            if(!base.Save()) return false;


            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewInternationalLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateInternationalLicense();
            }

            return false;
        }

        public static int GetActiveInternationalLicenseIDByDriverID(int driverId)
        {
            return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(driverId);
        }

        public static DataTable GetDriverInternationalLicenses(int driverId)
        {
            return clsInternationalLicenseData.GetDriverInternationalLicenses(driverId);
        }

    }
}
