# ArtHaus 🎨

[![Language](https://img.shields.io/badge/Language-C%23-blue.svg)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Service Architecture](https://img.shields.io/badge/Service-WCF%20%7C%20SOAP-orange.svg)](https://learn.microsoft.com/en-us/dotnet/framework/wcf/)
[![Database](https://img.shields.io/badge/Database-SQL%20Server%20Express-red.svg)](https://www.microsoft.com/en-us/sql-server/)

ArtHaus is a multi-tier e-commerce marketplace platform built on the .NET Framework that connects independent artists with art collectors. The application provides a secure environment for **artists to register and upload their artwork portfolios**, and for **customers to browse active galleries and complete purchases**. 

Crucially, the platform includes a robust administrative governance tier: **administrators must review and formally approve both newly registered artists and uploaded artworks** before they are activated and made visible to the public consumer marketplace.

The system utilizes a Service-Oriented Architecture (SOA), decoupling the interactive ASP.NET consumer website frontend from the heavy relational backend data validation, status moderation, and cryptographic processing managed by a **WCF Web Service**.

---

## 🏗️ Solution Architecture & Marketplace Data Flow

The platform securely segregates storefront interaction from administrative moderation workflows and backend data tracking:

```text
 [ Artist / Customer Browsers ]             [ System Administrator Dashboard ]
                │                                           │
                ▼                                           ▼
       [ ArtHaus_Website (ASP.NET Presentation Frontend Portal Layer) ]
                                     │
                                     ▼ (Secure SOAP / HTTP Service Layer Calls)
       [ ArtHaus WCF Service (Core Business Validation Engine) ]
                                     │
                                     ▼ (LINQ to SQL / Object Relational Maps)
                     [ Local SQL Server Express Instance ]
                        ├── dbo.Artworks (Pending/Approved pieces)
                        └── dbo.Listings (Active marketplace catalog)

Key Functional Workflows:
Artist & Artwork Submission: Registered creators upload image metadata and artist credentials via the frontend portal. These records are flagged as Pending within the database.

Administrative Moderation Pipeline: Administrators log into a secured administration layer. The WCF service handles state modification queries allowing the admin to inspect pending records and toggle approval flags.

Customer Purchase Funnel: Once approved by an administrator, the artist's profile and works automatically shift to active states. The WCF service pulls these records into the consumer storefront where collectors can browse and safely execute purchases.

📂 Repository Directory Tree

```text
[Directory Tree]
├── ArtHaus_Website/               # ASP.NET Presentation Frontend Project
│   ├── .vs/                       # Visual Studio IDE runtime configuration logs
│   ├── ArtHaus_Website/           # Web app views (Marketplace, Artist Uploads, Admin Approval Panels)
│   ├── packages/                  # NuGet dependency packages reference binaries
│   └── ArtHaus_Website.sln        # Main frontend workspace solution entry file
│
└── ArtHaus Service/               # backend Transaction & Core Service Tier
    ├── ArtHaus.sln                # Service layer development workspace solution file
    └── ArtHaus/                   # Core transactional project engine
        ├── App_Data/              # Internal storage location containing local databases
        ├── bin/ & obj/            # Compiled class binaries output pathways
        ├── ArtHaus.csproj         # C# project compilation definitions file
        ├── DataClasses1.dbml      # LINQ to SQL Relational Entity Model Map
        ├── Secrecy.cs             # Cryptographic security routines & user password hashing
        ├── IService1.cs           # Service contract endpoint interface blueprints (Upload, Approve, Buy)
        ├── Service1.svc           # Live WCF hosting interface marketplace gateway
        ├── Web.config             # Service execution properties & connection string maps
        └── *.sql                  # Database structural marketplace schema generation files

🗄️ Database Schema & Object Relational Mapping

The database schema manages the marketplace activities using local SQL tables generated from Object Explorer scripts. Status flags are tracked directly across tables and mapped via LINQ to SQL:
-DataClasses1.dbml: Seamlessly bridges data-tier rows into strongly typed C# business entities, letting the application execute status updates and purchase queries without raw string parsing.

🛠️ Installation & Setup Configuration

1. Database & WCF Service Execution
Open ArtHaus.sln inside Visual Studio.

If running on a fresh workspace setup, execute the SQL script schema files (dbo.Artworks.data.sql, dbo.Listings.data.sql) in your local SQL Server Object Explorer window to instantiate the transaction tables.

Verify that your connection string path within the service layer Web.config correctly targets your newly mounted database file.

Right-click Service1.svc and select View in Browser to initialize the WCF development service container.

2. Marketplace Frontend Startup
Open ArtHaus_Website.sln in a separate Visual Studio interface container.

If your WCF local host port changes upon booting up, right-click the Service Reference folder in the solution structure tree and select Update Service Reference to bind the web views to the new service proxy.

Press F5 to open up the fully operational ArtHaus web application catalog view. Log in with admin credentials to access the pending artist/artwork approval grid panel.




