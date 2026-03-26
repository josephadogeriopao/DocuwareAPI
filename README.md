# 🌐OPAOWebService

## **SOAP WCF Web Service**

**Author:** Joseph Adogeri

**Version:** 1.0.0

**Date:** March 24, 2026

---

## Description

A robust, production-ready C# WCF (Windows Communication Foundation) web service providing a comprehensive OPAO API. This system demonstrates how to handle financial data using both SOAP protocols within a single service.
## Authors

- [joseph adogeri](https://www.github.com/jadogeri) 
- [josephadogeriopao](https://github.com/josephadogeriopao)

## 📋 Table of Contents

<ul>
    <li><a href="#project-overview">Project Overview</a> </li>
    <li><a href="#architecture">Architecture</a> </li>
    <li><a href="#technology-stack">Technology Stack</a> </li>
    <li><a href="#prerequisites">Prerequisites</a> </li>
    <li><a href="#getting-started">Getting Started</a> </li>
    <li><a href="#configuration">Configuration</a> </li>
    <li><a href="#testing-the-service">Testing the Service</a> </li>
    <li><a href="#client-integration">Client Integration</a> </li>
</ul>

---

## **🏗 Project Overview**

This project provides a standard WCF implementation for a modern Docuware API serving as proxy and handles complex transactions. It is designed to be consumed by legacy ERP systems (via SOAP).


## **🏛 Architecture**
The system follows a Layered Service Architecture to ensure a strict separation of concerns between communication protocols, business logic, and data persistence.

| Layer | Responsibility | Example Files / Components |
|---|---|---|
| 🏠 Hosting | Runtime environment & Config | `Web.config` |
| 🛡️ Security |	Handles Authentication and Authorization . Manages message encryption. | `CustomCredentials.cs`, `CustomSecurityTokenManager.cs`, `CustomTokenSerializer.cs` |
| 📡 Service Interface | Acts as the Controller Layer. Defines the entry points, API contracts, and handles request/response mapping. | `DocuwareWebService.asmx.cs` |
| 🧠 Business Logic | Acts as the Service Layer. Contains the *brains* of the app, validation rules, and core calculations. | `TaxService.cs` |
| 💾 Data Access | Acts as the Repository Layer. Handles all database interactions and queries. | `TaxRepository.cs` |
| ⚙️ Infrastructure | Handles cross-cutting concerns like logging, security, and WCF configuration. | `Web.config`, `LoggingConfig.cs`, `TransactionServiceProxy.cs` |

------------------------------ 

<img src="./assets/images/project.png" alt="View Sketch 🎨" width="20%" height="400"/>

📁 Project Folder Structure :

```
OPAOWebService/
├── 📂 App_Config/              # ⚙️ Application Secrets & XML resources
├── 📂 App_Data/                # 💾 Local storage & XML resources
├── 📂 assets/
│   └── 📂 images/              # 🎨 project.png (Architecture Diagram)
├── 📂 Business/                # 🧠 Business Logic Layer (BLL)
│   └── 📂 Validators/          # ✅ Rule-based validation logic
├── 📂 Connected Services/      # 🔗 External SOAP/WSDL integrations
├── 📂 Data/                    # 💾 Data Access Layer (DAL)
│   ├── 📂 Constants/           # 🔑 Connection strings & static keys
│   ├── 📂 Providers/           # 🗄️ Oracle ODP.NET (v4.122.23.1)
│   └── 📂 Repositories/        # 🛠️ Repository Pattern implementation
├── 📂 Factories/               # 🏗️ Object instantiation & DI logic
├── 📂 Infrastructure/          # ⚙️ Cross-cutting concerns
│   ├── 📂 Helpers/             # 🛠️ Utility extensions
│   ├── 📂 Logger/              # 📝 System logging & diagnostics
│   ├── 📂 Proxy/               # 📡 WCF Client proxies
│   └── 📂 Security/            # 🛡️ WS-Security 1.0 (UsernameToken)
├── 📂 Models/                  # 📦 Data Structures
│   ├── 📂 DataContracts/       # 📡 DTOs for Service Interface
│   ├── 📂 Entities/            # 💾 Database domain models
│   └── 📂 Exceptions/          # ⚠️ Custom FaultContracts
├── 📂 Services/                # 🏠 Hosting Layer (WCF .svc files)
└── 📂 Utils/                   # 🔧 Common helper methods

 ```

## **💎 Technology Stack**
| Category | Component |
|---|---|
| 💻 Programming Languages | `C#`, `SQL` |
| 🛠️ IDE |	`Visual Studio 2026` |
| 🏠 Hosting |	`Internet Information Services (IIS)` |
| ⚙️ Framework | `WCF (Windows Communication Foundation) - .NET Framework 4.8` |
| 📡 Protocol |	`SOAP 1.2 (via wsHttpBinding)` |
| 🗄️ Database |	`Oracle Database (via ODP.NET Managed Driver) 122.23.1:` |
| 🛡️ Security |	`WS-Security 1.0 WCF Message Security` |
| 📝 Logging |	`SeriLog` |
| 📊 Documentation | `Mermaid` |
| 🧪 Testing | `NUnit Framework` |

## **🛠 Prerequisites**


🚀 Prerequisites
Before running or deploying the service, ensure your local development environment meets the following requirements:
## Windows Features (IIS & WCF)
You must enable the **WCF** Activation components in Windows to host the service locally.
- Enable **IIS**: Navigate to Turn Windows features on or off > Internet Information Services.
- **WCF** Services: Under .**NET** Framework 4.8 Advanced Services, ensure the following are checked:
o	✅ **HTTP** Activation (Required for .svc endpoints).
o	✅ **TCP** Activation (Required if using net.tcp bindings).
## Oracle Data Provider (ODP.NET)
The project utilizes the Oracle Managed Driver (v4.**122**.23.1). This driver is fully managed and does not require a heavy Oracle Client installation.
- 📦 Installation: Install the Oracle.ManagedDataAccess package via the NuGet Package Manager.
## Visual Studio 2026 Setup
Ensure the following workloads and components are installed via the Visual Studio Installer:
- Workload: **ASP**.**NET** and web development.
- Component: Windows Communication Foundation (Found under the *Individual components* tab).
- Tooling: Oracle Developer Tools for Visual Studio (Optional, for **EDMX** or Database project support).
## Database Connectivity
- Connection: Ensure your local tnsnames.ora or Easy Connect string is correctly configured within the web.config connection string.
- Version: The application requires access to an Oracle instance (v12c or higher).

## **🚀 Getting Started**

Follow these steps to configure your local environment and connect to the database and services.
1. Configuration Setup
The project uses template files for sensitive configurations. You must create local versions and fill in your credentials.
App Settings

   1. Rename appSettings.config.template to appSettings.config.
   2. Update the following keys with your local/dev credentials:
   * Database: DB_HOSTNAME, DB_PORT, DB_SID, DB_USERNAME, DB_PASSWORD
      * Web Account: USERNAME, PASSWORD, TRANS_NAME, JUR
      * Submit Mode: Set SUBMIT_MODE to Save (default), Commit, Validate, or ForceCommit.
   
WCF Endpoints

   1. Rename wcfEndpoints.config.template to wcfEndpoints.config.
   2. Update the address attribute in the <endpoint> tag with your specific service URL:
   
   <endpoint address="YOUR_CONNECTED_SERVICE_ADDRESS" ... />
   
   
2. Security (Production Only)
If deploying to a live IIS server, it is recommended to encrypt these sections using aspnet_regiis.

# Example to encrypt appSettings
aspnet_regiis -pef "appSettings" "C:\path\to\your\app"

------------------------------
Quick Tip for your .gitignore
To ensure you don't accidentally commit your passwords, make sure your .gitignore file includes these two lines:

appSettings.config
wcfEndpoints.config

## **⚙️ Configuration**
## **🧪 Testing the Service**

The project utilizes NUnit 3 as the primary testing framework. Tests are fully integrated into the Visual Studio **2026** ecosystem. ## Prerequisites for Testing Ensure the following packages are installed via NuGet in your Test Project:

- NUnit: The core testing framework.
- NUnit3TestAdapter: Allows Visual Studio Test Explorer to *see* and run the tests.
- Microsoft.**NET**.Test.Sdk: Required for the test engine to interface with the project.

### Running Tests via Test Explorer

    1. Open Test Explorer: Go to the top menu: Test > Test Explorer (or press Ctrl + E, T).
    2. Build the Solution: Click Build > Build Solution. The Test Explorer automatically scans your code for methods marked with the [Test] attribute.
    3. Run All: Click the Run All button (Green Play icon) in the Test Explorer window.
    4. Analyze Results:
    * ✅ Green Check: The test passed successfully.
    * ❌ Red X: The test failed. Check the Test Detail Summary at the bottom for the error message and Stack Trace.
    
### Debugging a Specific Test
If a test is failing within the Business or Data layers:

    1. Right-click the specific test in Test Explorer.
    2. Select Debug.
    3. Visual Studio will hit your breakpoints, allowing you to inspect the finalConnString or logic flow in real-time.

### Example Test Structure

```bash
using NUnit.Framework;
using OPAOWebService.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace OPAOWebService.Test.Unit.Utils
{
    [TestFixture]
    public class CommentUtilTests
    {
        #region Happy Paths 
        [Test]
        [Category("HappyPath")]
        public void GetComntNumbers_SingleValidElement_ReturnsCorrectId()
        {
            var elements = new List<XElement> { new XElement("COMNT", new XElement("COMNTNO", "101")) };
            var result = CommentUtil.GetComntNumbers(elements);
            Assert.That(result, Is.EqualTo(new List<int> { 101 }));
        }
```


## **💻 Client Integration**

---
