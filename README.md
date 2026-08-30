\# DVLD - Driving \& Vehicle License Department

A desktop application for managing driving and vehicle licensing operations, including people, drivers, applications, tests, and driving licenses.



\## Technologies



\- C#

\- .NET Framework

\- Windows Forms (WinForms)

\- ADO.NET

\- SQL Server

\- 3-Tier Architecture



\## Main Features



\- Manage people and their personal information

\- Manage users and user accounts

\- Manage drivers

\- Manage application types

\- Manage test types

\- Create and manage local driving license applications

\- Schedule and manage driving tests

\- Issue driving licenses for the first time

\- Renew driving licenses

\- Replace lost or damaged driving licenses

\- Detain and release driving licenses

\- Issue international driving licenses

\- View driver license history



\## Architecture



The project follows a 3-Tier Architecture to separate responsibilities and make the application easier to maintain and extend.



\### Presentation Layer

Responsible for the user interface and interaction with the user. Built using Windows Forms.



\### Business Layer

Contains the application's business logic and rules. It communicates with the Data Access Layer to retrieve and modify data.



\### Data Access Layer

Responsible for communicating with the SQL Server database using ADO.NET.



\### Layer Dependencies



Presentation Layer → Business Layer → Data Access Layer



\## Project Structure



```text

The Project/

│

├── DVLD\_PresentationLayer/

│   ├── Applications/

│   ├── Driver/

│   ├── Licenses/

│   ├── Login/

│   ├── People/

│   ├── Tests/

│   ├── Users/

│   ├── Resources/

│   └── DVLD\_PresentationLayer.sln

│

├── DVLD\_BusinessLayer/

│   └── Business logic classes

│

├── DVLD\_DataAccessLayer/

│   └── Database access classes

│

├── .gitignore

└── README.md

```

