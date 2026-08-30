using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BusinessLayer
{
    public class    clsApplication
    {
        public enum enMode { AddNew=0, Update=1};
        public enum enApplicationType { NewDrivingLicense=1, RenewDrivingLicense=2, ReplaceLostDrivingLicense=3, ReplaceDamageDrivingLicense=4,
                                         ReleaseDetainedDrivingLicense=5 ,NewInternationalLicense=6, RetakeTest=7}
        public enum enApplicationStatus { New=1, Cancelled=2, Completed=3 }
        public enMode Mode = enMode.AddNew;
        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public clsPeople PersonInfo { get; private set; }
        public string ApplicantFullName
        {
            get
            {
                return clsPeople.FindPersonInfoByID(ApplicantPersonID).FullName();
            }
        }
        public DateTime ApplicationDate { get; set; }
        public int ApplicationTypeID { get; set; }
        public clsManageApplicationTypes ApplicationType { get; private set; }
        public enApplicationStatus ApplicationStatus { get; set; }
        public string StutusText
        {
            get
            {
                switch(ApplicationStatus)
                {
                    case enApplicationStatus.New:
                        return "New";
                    case enApplicationStatus.Cancelled:
                        return "Cancelled";
                    case enApplicationStatus.Completed:
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }
        }
        public DateTime LastStutusDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUsers CreatedByUser { get; set; }


        public clsApplication()
        {
            this.ApplicationID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationType = new clsManageApplicationTypes();
            this.ApplicationStatus = enApplicationStatus.New;
            this.LastStutusDate = DateTime.MinValue;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.CreatedByUser = new clsUsers();
            this.Mode = enMode.AddNew;
        }

        private clsApplication(int applicationID, int applicantPersonID, DateTime applicationDate, int applicationTypeID, 
                                 enApplicationStatus applicationStatus, DateTime lastStatusDate, decimal paidFees, int createdByUserID)
        {
            this.ApplicationID = applicationID;
            this.ApplicantPersonID = applicantPersonID;
            this.PersonInfo = clsPeople.FindPersonInfoByID(applicantPersonID);
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = applicationTypeID;
            this.ApplicationType = clsManageApplicationTypes.FindApplicationType(applicationTypeID);
            this.ApplicationStatus = applicationStatus;
            this.LastStutusDate= lastStatusDate;
            this.PaidFees = paidFees;
            this.CreatedByUserID = createdByUserID;
            this.CreatedByUser = clsUsers.FindUserByID(createdByUserID) ;
            this.Mode = enMode.Update;
        }

        public static clsApplication GetApplicationInfoByID(int applicationID)
        {
            int ApplicantPersonID = -1, ApplicationTypeID=-1, CreatedByUserID=-1;
            byte ApplicationStatus = 0;
            DateTime ApplicationDate = DateTime.MinValue, LastStatusDate=DateTime.MinValue;
            decimal PaidFees = 0;
            if (clsApplicationData.FindApplicationById(applicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
            {
                return new clsApplication(applicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, (enApplicationStatus)ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            }
            else
                return null;

            
        }

        private bool _AddNewApplication()
        {
            this.ApplicationID = clsApplicationData.AddNewApplication(this.ApplicantPersonID, this.ApplicationDate,
                this.ApplicationTypeID, (byte)this.ApplicationStatus, this.LastStutusDate, 
                this.PaidFees, this.CreatedByUserID);

            return (this.ApplicationID != -1);
        }

        private bool _UpdateApplication()
        {
            return clsApplicationData.UpdateApplicationInfo(this.ApplicationID, this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID,
                (byte)this.ApplicationStatus, this.LastStutusDate, this.PaidFees, this.CreatedByUserID);
        }
       
        public bool Cancel()
        {
            return clsApplicationData.UpdateStatus(this.ApplicationID, (byte)enApplicationStatus.Cancelled);
        }
        public bool SetComplete()
        {
            return clsApplicationData.UpdateStatus(this.ApplicationID, (byte)enApplicationStatus.Completed);
        }
        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewApplication())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdateApplication();
            }
            return false;
        }

        public static bool DeleteApplication(int ApplicationID)
        {
            return clsApplicationData.DeleteApplication(ApplicationID);
        }

        public static bool ApplicationExists(int ApplicationID)
        {
            return clsApplicationData.DoesApplicationExist(ApplicationID);
        }

        public static bool UpdateStatus(int ApplicationID, enApplicationStatus NewStutus)
        {
            return clsApplicationData.UpdateStatus(ApplicationID, (byte)NewStutus);  

        }

        public static bool DoesPersonHaveActiveApplication(int PersonID, int ApplicationTypeID)
        {
            return clsApplicationData.DoesPersonHaveActiveApplication(PersonID, ApplicationTypeID);
        }

        public bool DoesPersonHaveActiveApplication(int ApplicationTypeID)
        {
            return clsApplicationData.DoesPersonHaveActiveApplication(this.ApplicantPersonID, ApplicationTypeID);
        }

        public static int GetActiveApplicationID(int PersonID, clsApplication.enApplicationType AppType)
        {
            return clsApplicationData.GetActiveApplicationID(PersonID, (int)AppType);
        }

        public static int GetActiveApplicationIDForLicenseClass(int PersonID, enApplicationType ApplicationTypeID, int LicenseClassID)
        {
            return clsApplicationData.GetActiveApplicationIDForLicenseClasses(PersonID, (int)ApplicationTypeID, LicenseClassID);
        }

        public int GetActiveApplicationID(clsApplication.enApplicationType ApplicationTypeID)
        {
            return clsApplicationData.GetActiveApplicationID(this.ApplicantPersonID, (int)ApplicationTypeID);
        }
    }
}
