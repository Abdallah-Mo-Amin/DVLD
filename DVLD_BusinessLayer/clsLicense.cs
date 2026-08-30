using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class clsLicense
    {
        public enum enMode { AddNew=1, Update=2 }
        enMode Mode = enMode.AddNew;
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public clsApplication ApplicationInfo { get; private set; }
        public int DriverID { get; set; }
        public clsDriver DriverInfo { get; private set; }
        public int LicenseClassID { get; set; }
        public clsLicenseClass LicenseClassInfo { get; private set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public float PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enum enIssueReason { FirstTime=1, Renew=2, ReplacementForDamaged=3, ReplacementForLost=4 }
        public enIssueReason IssueReason { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUsers CreatedByUser { get; private set; }
        public string IssueReasonText
        {
            get
            {
                return GetIssueReasonText(this.IssueReason); 
            }
        }

        public clsDetainedLicense DetainedInfo { get; set; }

        public bool IsDetained
        {
            get
            {
                return clsDetainedLicense.IsDetainedLicense(this.LicenseID);
            }
        }

        public clsLicense()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClassID = -1;
            this.IssueDate = DateTime.MinValue;
            this.ExpirationDate = DateTime.MinValue;
            this.Notes = string.Empty;
            this.PaidFees = 0;
            this.IsActive = false;
            this.IssueReason = enIssueReason.FirstTime;
            this.CreatedByUserID = -1;
            this.Mode = enMode.AddNew;

        }

        private clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID, 
            DateTime IssueDate, DateTime expirationDate,string Notes, float PaidFees, bool IsActive, enIssueReason IssueReason, int CreatedByUserID)
        {
            this.LicenseID= LicenseID;
            this.ApplicationID= ApplicationID;
            this.ApplicationInfo = clsApplication.GetApplicationInfoByID(ApplicationID);
            this.DriverID= DriverID;
            this.DriverInfo = clsDriver.FindDriverInfoByID(DriverID);
            this.LicenseClassID= LicenseClassID;
            this.LicenseClassInfo = clsLicenseClass.FindLicenseClassById(LicenseClassID);
            this.IssueDate= IssueDate;
            this.ExpirationDate= expirationDate;
            this.Notes= Notes;
            this.PaidFees= PaidFees;
            this.IsActive=IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedByUser = clsUsers.FindUserByID(CreatedByUserID);
            this.DetainedInfo = clsDetainedLicense.FindDetainedLiceneseInfoByLicenseID(LicenseID);
            this.Mode = enMode.Update;
        }


        public static clsLicense FindLicenseByLicenseID(int LicenseID)
        {
            int ApplicationID=-1, DriverID=-1, LicenseClassID=-1, createdByUserID=-1;
            DateTime issueDate= DateTime.MinValue, expirationDate= DateTime.MinValue;
            string notes = "";
            float paidFees = 0;
            bool isActive = false;
            byte issueReason = 0;

            if (clsLicenseData.GetLicenseInfoByID(LicenseID,ref ApplicationID, ref DriverID, ref LicenseClassID, 
                ref issueDate, ref expirationDate, ref notes, ref paidFees, ref isActive, ref issueReason, ref  createdByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClassID, issueDate, expirationDate,notes, paidFees, isActive, (enIssueReason)issueReason, createdByUserID);
            }
            else
                { return null; }
        }

        private bool _AddNewLicense()
        {
            
            this.LicenseID = clsLicenseData.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClassID, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);

            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {
            return clsLicenseData.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClassID, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
                    {
                        this.Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateLicense();
            }

            return false;
        }

        public static bool DeleteLicense(int  licenseID)
        {
            return clsLicenseData.DeleteLicense(licenseID);
        }

        public static bool IsLicenseExistByPersonID(int personID, int LicenseClassID)
        {
            return (GetActiveLicenseIDByPersonID(personID, LicenseClassID) != -1);
        }

        public static int GetActiveLicenseIDByPersonID(int personID, int LicenseClassID)
        {
            return clsLicenseData.GetActiveLicenseIDByPersonID(personID, LicenseClassID);
        }

        public static int DoesDriverHasInternationalLicense(int DriverID)
        {
            return clsLicenseData.DoesDriverHasInternationalLicense(DriverID);
        }
        public static DataTable GetLicenses(int DriverID)
        {
            return clsLicenseData.GetLicenses(DriverID);
        }

        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return clsLicenseData.GetInternationalLicenses(DriverID);
        }

        public bool IsLicenseExpired()
        {
            return (DateTime.Now > this.ExpirationDate);
        }

        public bool DeactivateCurrentLicense()
        {
            return clsLicenseData.DeactivateLicense(this.LicenseID);
        }

        public string GetIssueReasonText(enIssueReason IssueReason)
        {
            switch (IssueReason)
            {
                case enIssueReason.FirstTime:
                    return "First Time";
                case enIssueReason.Renew:
                    return "Renew";
                case enIssueReason.ReplacementForDamaged:
                    return "Replacement For Damaged";
                case enIssueReason.ReplacementForLost:
                    return "Replacement For Lost";
                default:
                    return "First Time";
            }

        }
        
        public int Detain(float FineFees, int CreatedByUserID)
        {
            clsDetainedLicense detainedLicense = new clsDetainedLicense();
            detainedLicense.LicenseID = this.LicenseID;
            detainedLicense.DetainDate = DateTime.Now;
            detainedLicense.FineFees = FineFees;
            detainedLicense.CreatedByUserID = CreatedByUserID;

            /*detainedLicense.IsReleased = false;
            detainedLicense.ReleaseDate = DateTime.MinValue;
            detainedLicense.ReleasedByUserID = -1;
            detainedLicense.ReleaseApplicationID = -1;*/


            if(!detainedLicense.Save())
            {
                return -1;
            }

            return detainedLicense.DetainedID;
        }
        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int ApplicationID)
        {
            clsApplication ReleaseApplication = new clsApplication();
            ReleaseApplication.ApplicantPersonID = this.DriverInfo.PersonID;
            ReleaseApplication.ApplicationDate = DateTime.Now;
            ReleaseApplication.ApplicationTypeID = (int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense;
            ReleaseApplication.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            ReleaseApplication.LastStutusDate = DateTime.Now;
            ReleaseApplication.PaidFees = Convert.ToDecimal(clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicense).ApplicationFees);
            ReleaseApplication.CreatedByUserID = ReleasedByUserID;
            if(!ReleaseApplication.Save())
            {
                ApplicationID = -1;
                return false;
            }

            ApplicationID = ReleaseApplication.ApplicationID;

            return this.DetainedInfo.ReleaseDetainedLicense(ReleasedByUserID, ApplicationID);
        }

        public clsLicense RenewLicense(string Notes ,int CreatedByUserID)
        {
            clsApplication RenewLicenseApplication = new clsApplication();
            RenewLicenseApplication.ApplicantPersonID = this.DriverInfo.PersonID;
            RenewLicenseApplication.ApplicationDate = DateTime.Now;
            RenewLicenseApplication.ApplicationTypeID = (int)clsApplication.enApplicationType.RenewDrivingLicense;
            RenewLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            RenewLicenseApplication.PaidFees = Convert.ToDecimal(clsManageApplicationTypes.FindApplicationType((int)clsApplication.enApplicationType.RenewDrivingLicense).ApplicationFees);
            RenewLicenseApplication.LastStutusDate = DateTime.Now;
            RenewLicenseApplication.CreatedByUserID = CreatedByUserID;
            if (!RenewLicenseApplication.Save())
            {    
                return null;
            }

            clsLicense NewLicense = new clsLicense();
            NewLicense.ApplicationID = RenewLicenseApplication.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClassID = this.LicenseClassID;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.ValidityLength);
            NewLicense.Notes = Notes;
            NewLicense.PaidFees = this.LicenseClassInfo.ClassFees;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = clsLicense.enIssueReason.Renew;
            NewLicense.CreatedByUserID = CreatedByUserID;

            if(!NewLicense.Save())
            {
                return null;
            }

            DeactivateCurrentLicense();
            return NewLicense;
        }

        public clsLicense Replace(enIssueReason issueReason, int CreatedByUserID)
        {
            clsApplication ReplaceApplication = new clsApplication();
            ReplaceApplication.ApplicantPersonID = this.DriverInfo.PersonID;
            ReplaceApplication.ApplicationDate = DateTime.Now;

            if(issueReason == enIssueReason.ReplacementForLost) 
                ReplaceApplication.ApplicationTypeID = (int)clsApplication.enApplicationType.ReplaceLostDrivingLicense;
            else if(issueReason == enIssueReason.ReplacementForDamaged)
                ReplaceApplication.ApplicationTypeID = (int)clsApplication.enApplicationType.ReplaceDamageDrivingLicense;

            ReplaceApplication.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            ReplaceApplication.LastStutusDate = DateTime.Now;
            ReplaceApplication.PaidFees = Convert.ToDecimal(clsManageApplicationTypes.FindApplicationType((int)ReplaceApplication.ApplicationTypeID).ApplicationFees);
            ReplaceApplication.CreatedByUserID = CreatedByUserID;
            if (!ReplaceApplication.Save())
            {
                return null;
            }


            clsLicense NewLicense = new clsLicense();
            NewLicense.ApplicationID = ReplaceApplication.ApplicationID;
            NewLicense.DriverID = this.DriverID;
            NewLicense.LicenseClassID = this.LicenseClassID;
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.ValidityLength);
            NewLicense.Notes = Notes;
            NewLicense.PaidFees = 0;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = issueReason;
          

            NewLicense.CreatedByUserID = CreatedByUserID;
            if (!NewLicense.Save())
            {
                return null;
            }
            DeactivateCurrentLicense();
            return NewLicense;

        }

        public static DataTable GetLocalLicensesByPersonID(int personID)
        {
            return clsLicenseData.GetLocalDrivingLicenseByPersonID(personID);
        }

        public static DataTable GetInternationalLicensesByPersonID(int PersonID)
        {
            return clsLicenseData.GetInternationalLicenseByPersonID(PersonID);
        }

        public static DataTable GetInternationalLicenseList()
        {
            return clsLicenseData.GetInternationalLicenseList();
        }

    }
}
